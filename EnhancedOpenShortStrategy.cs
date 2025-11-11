/// EnhancedOpenShortStrategy_Fixed.cs - 完整修正版
using Intelligence;
using Package;
using System;
using System.Collections.Generic;

namespace DayTradingSystem
{
    /// <summary>
    /// 增強版開盤做空策略 - 支持分批鋪單、停損、分批停利
    /// 修正：正確使用 PI31001 (逐筆成交) 和 PI31002 (五檔報價)
    /// </summary>
    public class EnhancedOpenShortStrategy : ITradingStrategy
    {
        public string Name => "增強版開盤做空策略";
        public event EventHandler<TradeSignal> OnSignalGenerated;

        private readonly EnhancedStrategyConfig _config;
        private readonly TradingService _tradingService;
        private BatchOrderManager _batchManager;

        // 策略狀態
        private decimal _openPrice = 0m;
        private decimal _referencePrice = 0m;
        private bool _isInitialized = false;
        private bool _isOpeningPriceConfirmed = false;
        private bool _entryConditionMetForDay = false;
        private bool _entryExecuted = false;

        public EnhancedOpenShortStrategy(EnhancedStrategyConfig config, TradingService tradingService)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _tradingService = tradingService ?? throw new ArgumentNullException(nameof(tradingService));
        }

        public void Initialize(decimal openPrice, decimal referencePrice)
        {
            _referencePrice = referencePrice;

            if (_referencePrice > 0)
            {
                _isInitialized = true;
                SendInfoSignal($"策略初始化 ✓ - 昨收:{_referencePrice:F2}");

                if (_config.BatchEntry.Enabled)
                {
                    SendInfoSignal($"分批鋪單: {_config.BatchEntry.PriceStepPercent}%級距, " +
                        $"{_config.BatchEntry.LotsPerStep}張/級, 最多{_config.BatchEntry.MaxTotalLots}張, " +
                        $"最高漲幅{_config.BatchEntry.MaxRisePercent}%");
                }
                if (_config.StopLoss.Enabled)
                {
                    SendInfoSignal($"停損設置: {_config.StopLoss.TriggerPercent}%");
                }
                if (_config.BatchExit.Enabled)
                {
                    SendInfoSignal($"分批停利: {_config.BatchExit.BatchCount}批次, " +
                        $"{_config.BatchExit.IntervalSeconds}秒間隔");
                }
            }
            else
            {
                SendInfoSignal($"策略初始化 ✗ - 缺少昨收價");
            }
        }

        public void ResetDailyState()
        {
            _openPrice = 0m;
            _isInitialized = false;
            _isOpeningPriceConfirmed = false;
            _entryConditionMetForDay = false;
            _entryExecuted = false;
            _batchManager?.Reset();
        }

        /// <summary>
        /// Tick 事件處理 - 使用 PI31001 (逐筆成交)
        /// </summary>
        public void OnTick(MonitoredStock stockData, PI31001 matchData)
        {
            if (stockData == null || !_isInitialized)
                return;

            var currentTime = DateTime.Now.TimeOfDay;
            var currentPrice = stockData.Price;

            // 確認開盤價
            if (!_isOpeningPriceConfirmed && currentTime >= new TimeSpan(9, 0, 0) && currentPrice > 0)
            {
                if (_openPrice == 0m)
                {
                    _openPrice = currentPrice;
                }

                if (_openPrice > 0 && _referencePrice > 0)
                {
                    _isOpeningPriceConfirmed = true;

                    if (_openPrice >= _referencePrice)
                    {
                        _entryConditionMetForDay = true;
                        decimal risePercent = (_openPrice - _referencePrice) / _referencePrice * 100;
                        SendInfoSignal($"開盤價確認: {_openPrice:F2} >= 昨收: {_referencePrice:F2} ({risePercent:F2}%) ✓ | 今日允許進場");

                        // 初始化批量管理器
                        if (_config.BatchEntry.Enabled)
                        {
                            _batchManager = new BatchOrderManager(stockData.Symbol, _config, _tradingService);
                            _batchManager.OnLog += (msg) => SendInfoSignal(msg);
                            _batchManager.OnSignalGenerated += (signal) => OnSignalGenerated?.Invoke(this, signal);
                        }
                    }
                    else
                    {
                        _entryConditionMetForDay = false;
                        string reason = _openPrice == _referencePrice ? "平盤開" : "低開";
                        SendInfoSignal($"開盤價確認: {_openPrice:F2} < 昨收: {_referencePrice:F2} ✗ | {reason}，今日不進場");
                        _entryExecuted = true;
                    }
                }
            }

            // 進場邏輯
            if (!_entryExecuted && _entryConditionMetForDay)
            {
                if (currentTime >= _config.BatchEntry.StartTime && currentTime <= _config.BatchEntry.EndTime)
                {
                    ExecuteEntry(stockData);
                }
            }

            // 持倉管理
            if (_batchManager != null && _batchManager.TheoreticalPosition.ConfirmedQty > 0)
            {
                // 檢查自動刪單
                _batchManager.CheckAutoCancel(currentTime);

                // 檢查停損
                _batchManager.CheckStopLoss(stockData);

                // 檢查分批停利
                _batchManager.CheckBatchExit(stockData, currentTime);
            }

            // 收盤平倉
            if (currentTime >= new TimeSpan(13, 24, 50) &&
                _batchManager?.TheoreticalPosition.ConfirmedQty > 0)
            {
                ExecuteFinalExit(stockData);
            }
        }

        /// <summary>
        /// 深度行情更新 - 使用 PI31002 (五檔報價)
        /// </summary>
        public void OnDepthUpdate(MonitoredStock stockData, PI31002 depthData)
        {
            // PI31002 包含五檔買賣價量資訊
            // 主要用於更新昨收價、買賣價等參考資訊
            // 策略主要使用逐筆成交數據，五檔資訊作為輔助參考

            if (depthData == null || stockData == null)
                return;

            // 可以在此處添加基於五檔資訊的額外邏輯
            // 例如：檢查買賣價差、五檔總量等
        }

        private void ExecuteEntry(MonitoredStock stockData)
        {
            if (_entryExecuted)
                return;

            _entryExecuted = true;

            if (_config.BatchEntry.Enabled && _batchManager != null)
            {
                // 執行分批鋪單
                _batchManager.ExecuteBatchEntry(stockData);
            }
            else
            {
                // 傳統單筆進場
                ExecuteSimpleEntry(stockData);
            }
        }

        private void ExecuteSimpleEntry(MonitoredStock stockData)
        {
            var entryPrice = stockData.AskPrice > 0 ? stockData.AskPrice : stockData.Price;
            if (entryPrice <= 0)
                return;

            var sharesToTrade = CalculateShares(entryPrice, _config.CapitalAllocation);
            if (sharesToTrade <= 0)
                return;

            decimal openRisePct = (_openPrice - _referencePrice) / _referencePrice * 100;

            OnSignalGenerated?.Invoke(this, new TradeSignal
            {
                Symbol = stockData.Symbol,
                Action = TradeAction.OpenShort,
                Reason = $"開盤做空 (開盤漲幅:{openRisePct:F2}%)",
                Price = entryPrice,
                Volume = sharesToTrade,
                Time = DateTime.Now
            });
        }

        private void ExecuteFinalExit(MonitoredStock stockData)
        {
            if (_batchManager == null)
                return;

            int remainingQty = _batchManager.TheoreticalPosition.ConfirmedQty;
            if (remainingQty <= 0)
                return;

            var exitPrice = stockData.AskPrice > 0 ? stockData.AskPrice : stockData.Price;

            OnSignalGenerated?.Invoke(this, new TradeSignal
            {
                Symbol = stockData.Symbol,
                Action = TradeAction.CloseShort,
                Reason = $"收盤平倉 @ {exitPrice:F2}",
                Price = exitPrice,
                Volume = remainingQty,
                Time = DateTime.Now
            });
        }

        /// <summary>
        /// 供外部調用以更新訂單狀態
        /// </summary>
        public void OnOrderUpdate(LiveOrder order)
        {
            _batchManager?.OnOrderUpdate(order);
        }

        /// <summary>
        /// 供外部調用以更新成交信息
        /// </summary>
        public void OnDealReport(string orderNo, decimal price, int quantity, DateTime fillTime)
        {
            _batchManager?.OnDealReport(orderNo, price, quantity, fillTime);
        }

        /// <summary>
        /// 獲取理論部位信息
        /// </summary>
        public TheoreticalPosition GetTheoreticalPosition()
        {
            return _batchManager?.TheoreticalPosition;
        }

        /// <summary>
        /// 獲取批量訂單管理器（供主程式訪問）
        /// </summary>
        public BatchOrderManager GetBatchOrderManager()
        {
            return _batchManager;
        }

        private int CalculateShares(decimal price, decimal capital)
        {
            if (price <= 0)
                return 0;

            var numShares = (int)(capital / price);
            return (int)(Math.Floor(numShares / 1000.0) * 1000);
        }

        private void SendInfoSignal(string message)
        {
            OnSignalGenerated?.Invoke(this, new TradeSignal
            {
                Action = TradeAction.Info,
                Reason = message,
                Price = 0,
                Volume = 0,
                Time = DateTime.Now
            });
        }
    }
}