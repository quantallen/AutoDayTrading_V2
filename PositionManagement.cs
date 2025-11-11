// PositionManagement.cs - 完整修正版 (移除重複定義)
using Package; // [整合] 引用 KGI API 的 Package 命名空間
using Smart;   // [整合] 引用 KGI API 的 Smart 命名空間 (包含 SIDE_FLAG)
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace DayTradingSystem
{
    /// <summary>
    /// 交易記錄
    /// </summary>
    public class TradeRecord
    {
        public string TradeId { get; set; }
        public string Symbol { get; set; }
        public string StockName { get; set; }
        public TradeAction Action { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime Time { get; set; }
        public string Reason { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal TransactionTax { get; set; }

        public decimal NetAmount => Action == TradeAction.OpenShort ?
            -(Price * Quantity) - TransactionFee - TransactionTax :
            (Price * Quantity) - TransactionFee - TransactionTax;
    }

    /// <summary>
    /// 部位資訊
    /// </summary>
    public class Position
    {
        public string Symbol { get; set; }
        public string StockName { get; set; }
        public int Quantity { get; set; }
        public decimal FirstEntryPrice { get; set; }
        public decimal AvgEntryPrice { get; set; }
        public int EntryCount { get; set; }
        private decimal _currentLastPrice = 0m;
        private decimal _currentBidPrice = 0m;
        private decimal _currentAskPrice = 0m;

        // [新增] 中台庫存資訊
        public int BrokerQuantity { get; set; } // 券商中台的實際庫存
        public decimal BrokerAvgCost { get; set; } // 券商中台的平均成本
        public bool IsSyncedWithBroker { get; set; } // 是否已與中台同步

        public decimal CurrentLastPrice { get => _currentLastPrice; set => _currentLastPrice = value; }
        public decimal CurrentBidPrice { get => _currentBidPrice; set => _currentBidPrice = value; }
        public decimal CurrentAskPrice { get => _currentAskPrice; set => _currentAskPrice = value; }

        public string EntryPriceDisplay => EntryCount <= 1 ? FirstEntryPrice.ToString("F2") : $"{AvgEntryPrice:F2} (均)";
        public decimal ExitReferencePrice => _currentAskPrice > 0 ? _currentAskPrice : _currentLastPrice;
        public DateTime OpenTime { get; set; }
        public decimal TotalCost { get; set; }

        // [修改] 使用中台庫存計算未實現損益
        public decimal UnrealizedPnL => CalculateUnrealizedPnL();
        public decimal UnrealizedPnLPercent => TotalCost > 0 ? (UnrealizedPnL / Math.Abs(TotalCost)) * 100 : 0;
        public string Status
        {
            get
            {
                if (!IsSyncedWithBroker)
                    return "待確認";
                return Quantity > 0 ? "持倉中" : "已平倉";
            }
        }

        private decimal CalculateUnrealizedPnL()
        {
            // [修改] 優先使用中台庫存
            int qty = IsSyncedWithBroker ? BrokerQuantity : Quantity;
            if (qty == 0) return 0;

            decimal exitPrice = _currentLastPrice > 0 ? _currentLastPrice : _currentAskPrice;
            if (exitPrice == 0) return 0;

            // 使用中台平均成本或本地平均成本
            decimal avgPrice = IsSyncedWithBroker && BrokerAvgCost > 0 ? BrokerAvgCost : AvgEntryPrice;

            // 做空損益 = (進場均價 - 現在市價) * 股數
            return (avgPrice - exitPrice) * qty;
        }
    }

    /// <summary>
    /// 部位摘要
    /// </summary>
    public class PositionSummary
    {
        public int OpenPositions { get; set; }
        public decimal TotalUnrealizedPnL { get; set; }
        public decimal TotalRealizedPnL { get; set; }
        public decimal TotalTransactionCosts { get; set; }
        public decimal NetPnL => TotalUnrealizedPnL + TotalRealizedPnL;

        // [新增] 同步狀態資訊
        public int SyncedPositions { get; set; }
        public int UnsyncedPositions { get; set; }
    }

    /// <summary>
    /// 部位管理器 - 優化版本,支援中台庫存同步
    /// </summary>
    public class PositionManager
    {
        private BindingList<Position> _positions;
        private BindingList<TradeRecord> _tradeRecords;
        private Dictionary<string, Position> _positionLookup;

        // [修改] 改為公開屬性以便於狀態保存
        public decimal TotalRealizedPnL { get; private set; } = 0m;

        private const decimal BROKERAGE_RATE = 0.001425m;
        private const decimal BROKERAGE_DISCOUNT = 0.3m;
        private const decimal DAY_TRADE_TRANSACTION_TAX_RATE = 0.0015m;
        private const int MIN_BROKERAGE_FEE = 20;

        public PositionManager()
        {
            _positions = new BindingList<Position>();
            _tradeRecords = new BindingList<TradeRecord>();
            _positionLookup = new Dictionary<string, Position>();
        }

        public BindingList<Position> Positions => _positions;
        public BindingList<TradeRecord> TradeRecords => _tradeRecords;

        /// <summary>
        /// 計算手續費
        /// </summary>
        public decimal CalculateBrokerageFee(decimal amount)
        {
            var fee = Math.Abs(amount) * BROKERAGE_RATE * BROKERAGE_DISCOUNT;
            return Math.Round(Math.Max(fee, MIN_BROKERAGE_FEE));
        }

        /// <summary>
        /// 計算交易稅
        /// </summary>
        public decimal CalculateTransactionTax(decimal amount, TradeAction action)
        {
            // 當沖賣出時的證交稅率 (台股為 0.15%)
            if (action == TradeAction.OpenShort)
            {
                return Math.Round(Math.Abs(amount) * DAY_TRADE_TRANSACTION_TAX_RATE);
            }
            return 0; // 買進平倉無證交稅
        }

        /// <summary>
        /// 處理成交回報 (來自KGI API)
        /// </summary>
        public void ProcessDealReport(PT04011 deal, string stockName, string reason)
        {
            string symbol = deal.StockID.Trim();
            TradeAction action = (deal.Side == 'S') ? TradeAction.OpenShort : TradeAction.CloseShort;

            if (!decimal.TryParse(deal.PriceN, out decimal price))
            {
                Console.WriteLine($"Error parsing deal price: {deal.PriceN} for symbol {symbol}");
                return;
            }

            if (!int.TryParse(deal.DealQtyN, out int dealQtyInLots))
            {
                Console.WriteLine($"Error parsing deal quantity: {deal.DealQtyN} for symbol {symbol}");
                return;
            }

            int quantity = dealQtyInLots * 1000;
            var amount = price * quantity;
            var brokerageFee = CalculateBrokerageFee(amount);
            var transactionTax = CalculateTransactionTax(amount, action);

            var tradeRecord = new TradeRecord
            {
                TradeId = deal.OrderNo.Trim(),
                Symbol = symbol,
                StockName = stockName,
                Action = action,
                Quantity = quantity,
                Price = price,
                Time = DateTime.Now,
                Reason = reason,
                TransactionFee = brokerageFee,
                TransactionTax = transactionTax
            };

            _tradeRecords.Insert(0, tradeRecord);
            UpdatePositionFromDeal(tradeRecord);
        }

        /// <summary>
        /// 處理交易信號 (來自策略)
        /// </summary>
        public void ProcessTradeSignal(TradeSignal signal, string stockName)
        {
            var amount = signal.Price * signal.Volume;
            var brokerageFee = CalculateBrokerageFee(amount);
            var transactionTax = CalculateTransactionTax(amount, signal.Action);

            var tradeRecord = new TradeRecord
            {
                TradeId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                Symbol = signal.Symbol,
                StockName = stockName,
                Action = signal.Action,
                Quantity = signal.Volume,
                Price = signal.Price,
                Time = signal.Time,
                Reason = signal.Reason,
                TransactionFee = brokerageFee,
                TransactionTax = transactionTax
            };

            _tradeRecords.Insert(0, tradeRecord);
            UpdatePositionFromDeal(tradeRecord);
        }

        /// <summary>
        /// 更新部位 (根據交易記錄)
        /// </summary>
        private void UpdatePositionFromDeal(TradeRecord trade)
        {
            if (!_positionLookup.TryGetValue(trade.Symbol, out Position position))
            {
                position = new Position
                {
                    Symbol = trade.Symbol,
                    StockName = trade.StockName,
                    IsSyncedWithBroker = false // 新部位預設未同步
                };
                _positions.Add(position);
                _positionLookup[trade.Symbol] = position;
            }

            if (trade.Action == TradeAction.OpenShort)
            {
                if (position.Quantity == 0)
                {
                    position.FirstEntryPrice = trade.Price;
                    position.OpenTime = trade.Time;
                }

                decimal newTotalCost = position.TotalCost + (trade.Price * trade.Quantity);
                position.Quantity += trade.Quantity;
                position.TotalCost = newTotalCost;
                position.AvgEntryPrice = newTotalCost / position.Quantity;
                position.EntryCount++;
            }
            else if (trade.Action == TradeAction.CloseShort)
            {
                if (position.Quantity >= trade.Quantity)
                {
                    decimal realizedPnL = (position.AvgEntryPrice - trade.Price) * trade.Quantity - trade.TransactionFee - trade.TransactionTax;
                    TotalRealizedPnL += realizedPnL;

                    decimal remainingRatio = (decimal)(position.Quantity - trade.Quantity) / position.Quantity;
                    position.TotalCost *= remainingRatio;
                    position.Quantity -= trade.Quantity;
                }

                if (position.Quantity <= 0)
                {
                    _positions.Remove(position);
                    _positionLookup.Remove(trade.Symbol);
                    return;
                }
            }
            RefreshPosition(position);
        }

        /// <summary>
        /// 處理中台庫存回報
        /// </summary>
        public void ProcessInventoryReport(List<InventoryItem> inventoryList)
        {
            foreach (var item in inventoryList)
            {
                string symbol = item.StockId.Trim();
                int canSellQty = item.CanSellQty;
                decimal avgCost = item.AvgCost;

                // 只處理做空部位 (canSellQty > 0 表示有做空庫存)
                if (canSellQty <= 0)
                {
                    // 如果中台顯示沒有庫存,但本地有記錄,標記為不一致
                    if (_positionLookup.TryGetValue(symbol, out var existingPos))
                    {
                        if (existingPos.Quantity > 0)
                        {
                            Console.WriteLine($"[警告] {symbol} 本地有庫存但中台無庫存,可能已平倉");
                            existingPos.Quantity = 0;
                            existingPos.BrokerQuantity = 0;
                            existingPos.IsSyncedWithBroker = true;
                            RefreshPosition(existingPos);
                        }
                    }
                    continue;
                }

                Position position;
                bool isNewPosition = false;

                if (!_positionLookup.TryGetValue(symbol, out position))
                {
                    // 中台有庫存但本地沒有記錄,可能是程式重啟後的部位
                    position = new Position
                    {
                        Symbol = symbol,
                        StockName = item.StockName.Trim(),
                        Quantity = canSellQty,
                        AvgEntryPrice = avgCost,
                        FirstEntryPrice = avgCost,
                        EntryCount = 1,
                        OpenTime = DateTime.Now,
                        TotalCost = avgCost * canSellQty
                    };
                    _positions.Add(position);
                    _positionLookup[symbol] = position;
                    isNewPosition = true;
                }

                // 更新中台庫存資訊
                position.BrokerQuantity = canSellQty;
                position.BrokerAvgCost = avgCost;
                position.IsSyncedWithBroker = true;

                // 如果本地數量與中台不一致,調整本地記錄
                if (position.Quantity != canSellQty)
                {
                    Console.WriteLine($"[同步] {symbol} 本地庫存={position.Quantity}, 中台庫存={canSellQty}, 以中台為準");

                    // 如果是現有部位且數量不同,可能是部分成交未正確記錄
                    if (!isNewPosition && position.Quantity > 0)
                    {
                        // 保留本地的進場價格資訊,但調整數量
                        position.Quantity = canSellQty;
                    }
                    else
                    {
                        // 完全採用中台資訊
                        position.Quantity = canSellQty;
                        position.AvgEntryPrice = avgCost;
                        position.TotalCost = avgCost * canSellQty;
                    }
                }

                RefreshPosition(position);
            }

            // 檢查本地是否有中台沒有的部位
            var brokerSymbols = new HashSet<string>(inventoryList.Select(i => i.StockId.Trim()));
            var localSymbolsToCheck = _positionLookup.Keys.Where(s => !brokerSymbols.Contains(s)).ToList();

            foreach (var symbol in localSymbolsToCheck)
            {
                var position = _positionLookup[symbol];
                if (position.Quantity > 0)
                {
                    Console.WriteLine($"[警告] {symbol} 本地有庫存但中台查詢結果中沒有,標記為待確認");
                    position.IsSyncedWithBroker = false;
                    RefreshPosition(position);
                }
            }
        }

        /// <summary>
        /// 更新當前價格
        /// </summary>
        public void UpdateCurrentPrices(string symbol, decimal lastPrice, decimal bidPrice, decimal askPrice)
        {
            if (_positionLookup.TryGetValue(symbol, out Position position))
            {
                position.CurrentLastPrice = lastPrice;
                position.CurrentBidPrice = bidPrice;
                position.CurrentAskPrice = askPrice;
                RefreshPosition(position);
            }
        }

        /// <summary>
        /// 刷新UI顯示
        /// </summary>
        private void RefreshPosition(Position position)
        {
            var index = _positions.IndexOf(position);
            if (index >= 0)
            {
                _positions.ResetItem(index);
            }
        }

        /// <summary>
        /// 獲取部位摘要
        /// </summary>
        public PositionSummary GetPositionSummary()
        {
            var totalTransactionCosts = _tradeRecords.Sum(t => t.TransactionFee + t.TransactionTax);
            var totalUnrealizedPnL = _positions.Sum(p => p.UnrealizedPnL);
            var syncedCount = _positions.Count(p => p.IsSyncedWithBroker && p.Quantity > 0);
            var unsyncedCount = _positions.Count(p => !p.IsSyncedWithBroker && p.Quantity > 0);

            return new PositionSummary
            {
                OpenPositions = _positions.Count(p => p.Quantity > 0),
                TotalUnrealizedPnL = totalUnrealizedPnL,
                TotalRealizedPnL = this.TotalRealizedPnL,
                TotalTransactionCosts = totalTransactionCosts,
                SyncedPositions = syncedCount,
                UnsyncedPositions = unsyncedCount
            };
        }

        /// <summary>
        /// 復原狀態 (用於程式重啟後恢復)
        /// </summary>
        public void RestoreState(BindingList<Position> positions, BindingList<TradeRecord> tradeRecords, decimal totalRealizedPnL)
        {
            _positions.Clear();
            _tradeRecords.Clear();
            _positionLookup.Clear();

            TotalRealizedPnL = totalRealizedPnL;

            // 必須先加載交易記錄，然後是持倉
            if (tradeRecords != null)
            {
                foreach (var record in tradeRecords.Reverse()) // 確保順序正確
                {
                    _tradeRecords.Add(record);
                }
            }
            if (positions != null)
            {
                foreach (var position in positions)
                {
                    _positions.Add(position);
                    _positionLookup[position.Symbol] = position;
                }
            }
        }

        /// <summary>
        /// 清除每日記錄
        /// </summary>
        public void ClearDailyRecords()
        {
            _tradeRecords.Clear();
            _positions.Clear();
            _positionLookup.Clear();
            TotalRealizedPnL = 0;
        }

        /// <summary>
        /// 標記所有部位為未同步 (用於重新查詢)
        /// </summary>
        public void MarkAllPositionsAsUnsynced()
        {
            foreach (var position in _positions)
            {
                position.IsSyncedWithBroker = false;
                RefreshPosition(position);
            }
        }
    }
}