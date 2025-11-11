// TradingService.cs - 完整修正版 (移除重複定義)
using Intelligence;
using Package;
using Smart;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DayTradingSystem
{
    /// <summary>
    /// 即時委託狀態
    /// </summary>
    public enum LiveOrderStatus
    {
        Pending,         // 等待送出
        Submitted,       // 已送出
        PartiallyFilled, // 部分成交
        FullyFilled,     // 完全成交
        Cancelled,       // 已取消
        Failed           // 失败
    }

    /// <summary>
    /// 即時委託單
    /// </summary>
    public class LiveOrder
    {
        // --- 核心識別資訊 ---
        public long RequestId { get; }
        public string Cntn { get; set; }
        public string OrderNo { get; set; }
        public string Symbol { get; }
        public TradeAction Action { get; }

        // --- 委託內容 ---
        public decimal Price { get; }
        public int OriginalQty { get; }

        // --- 狀態與成交回報 ---
        public int TotalFilledQty { get; set; }
        public int RemainingQty => OriginalQty - TotalFilledQty;
        public LiveOrderStatus Status { get; set; }
        public string StatusMessage { get; set; }

        // --- 詳細委託回報資訊 (來自 PT04010) ---
        public string BrokerId { get; set; }
        public string Account { get; set; }
        public string OrderTime { get; set; }
        public string TimeInForce { get; set; }
        public string PriceFlag { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        // --- 最新成交資訊 (來自 PT04011) ---
        public decimal LastDealPrice { get; set; }
        public int LastDealQty { get; set; }
        public decimal AvgFillPrice { get; set; }

        // --- 系統時間 ---
        public DateTime CreatedTime { get; }
        public DateTime LastUpdateTime { get; set; }

        // --- 策略相關 ---
        public EnhancedStrategyConfig StrategySettings { get; set; }
        public int ChaseAttempts { get; set; } = 0;

        public LiveOrder(long requestId, TradeSignal signal, EnhancedStrategyConfig settings)
        {
            RequestId = requestId;
            Symbol = signal.Symbol;
            Action = signal.Action;
            Price = signal.Price;
            OriginalQty = signal.Volume;
            StrategySettings = settings;
            Status = LiveOrderStatus.Pending;
            StatusMessage = "等待委託請求回報";
            CreatedTime = DateTime.Now;
            LastUpdateTime = DateTime.Now;
        }

        public void UpdateStatus(LiveOrderStatus newStatus, string message)
        {
            Status = newStatus;
            StatusMessage = message;
            LastUpdateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 下單類型
    /// </summary>
    public enum OrderType { SelfShort, DayTradeShort, Ordinary }

    /// <summary>
    /// 價格類型
    /// </summary>
    public enum PriceFlag { Limit, Market, MarketRange }

    /// <summary>
    /// 交易服務 - 負責與KGI交易主機通訊
    /// </summary>
    public class TradingService
    {
        private TaiFexCom _tfcom;
        private bool _isLoggedIn = false;
        private readonly UTF8Encoding _encoding = new UTF8Encoding();

        private string _serverIp = "10.4.99.71";
        private ushort _serverPort = 8000;
        private string _userId = "";
        private string _userPwd = "";

        public string BrokerId { get; set; } = "";
        public string Account { get; set; } = "";
        public string SubAccount { get; set; } = "";
        public string AgentId { get; set; } = "";

        private readonly ConcurrentDictionary<long, LiveOrder> _pendingOrdersByReqId = new ConcurrentDictionary<long, LiveOrder>();
        private readonly ConcurrentDictionary<string, LiveOrder> _liveOrdersByCntn = new ConcurrentDictionary<string, LiveOrder>();
        private readonly ConcurrentDictionary<string, LiveOrder> _liveOrdersByOrderNo = new ConcurrentDictionary<string, LiveOrder>();

        // PT04308分批接收管理
        private readonly List<PT04308_1> _inventoryBuffer = new List<PT04308_1>();
        private readonly object _inventoryLock = new object();

        public event Action<string> OnLogMessage;
        public event Action<bool, string> OnLoginStatusChanged;
        public event Action<PT04010> OnOrderReportReceived;
        public event Action<PT04011> OnDealReportReceived;
        public event Action<LiveOrder> OnOrderUpdate;
        public event Action<List<InventoryItem>> OnInventoryReceived;
        public event Action<string> OnServerTimeReceived;

        public bool IsLoggedIn => _isLoggedIn;
        public string ServerAddress => $"{_serverIp}:{_serverPort}";

        public TradingService() { }

        public void SetConnectionParams(string ip, ushort port, string userId, string pwd)
        {
            _serverIp = ip;
            _serverPort = port;
            _userId = userId;
            _userPwd = pwd;
        }

        public void SetAccountInfo(string brokerId, string account, string subAccount = "", string agentId = "")
        {
            BrokerId = brokerId;
            Account = account;
            SubAccount = subAccount;
            AgentId = agentId;
        }

        public void ConnectAndLogin()
        {
            try
            {
                OnLogMessage?.Invoke($"[交易服務] 準備連線至交易主機 {_serverIp}:{_serverPort}");
                _tfcom = new TaiFexCom(_serverIp, _serverPort, "API", Language.Chinese);
                _tfcom.OnGetStatus += OnGetStatus;
                _tfcom.OnRcvMessage += OnRcvMessage;
                _tfcom.OnRcvServerTime += OnRcvServerTime;
                _tfcom.OnRecoverStatus += OnRecoverStatus;

                // 設置自動註冊與回補
                _tfcom.AutoSubReportSecurity = true;
                _tfcom.AutoRecoverReportSecurity = true;

                OnLogMessage?.Invoke($"[交易服務] 連線請求已送出，等待回應...");
                _tfcom.LoginDirect(_serverIp, _serverPort, _userId, _userPwd, ' ');
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 連線失敗: {ex.Message}");
                OnLoginStatusChanged?.Invoke(false, $"連線失敗: {ex.Message}");
            }
        }

        public void Logout()
        {
            try
            {
                _tfcom?.Logout();
                _isLoggedIn = false;
                OnLogMessage?.Invoke("[交易服務] 已登出");
                OnLoginStatusChanged?.Invoke(false, "已登出");
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 登出時發生錯誤: {ex.Message}");
            }
        }

        /// <summary>
        /// 下單 - 根據KGI API正確實作
        /// </summary>
        public long PlaceOrder(TradeSignal signal, OrderType orderType, PriceFlag priceFlag,
                              DayTradingSystem.TimeInForce timeInForce, EnhancedStrategyConfig strategySettings,
                              bool isChaseOrder = false)
        {
            // 基本驗證
            if (signal.Action == TradeAction.None || signal.Action == TradeAction.Info)
            {
                OnLogMessage?.Invoke($"[交易服務] 下單被阻擋：無效的交易動作 ({signal.Action})");
                return -1;
            }
            if (signal.Volume <= 0)
            {
                OnLogMessage?.Invoke($"[交易服務] 下單被阻擋：數量無效 ({signal.Volume})");
                return -1;
            }
            if (priceFlag == PriceFlag.Limit && signal.Price <= 0)
            {
                OnLogMessage?.Invoke($"[交易服務] 下單被阻擋：限價單價格無效 ({signal.Price})");
                return -1;
            }
            if (!_isLoggedIn)
            {
                OnLogMessage?.Invoke("[交易服務] 下單失敗：尚未登入");
                return -1;
            }

            try
            {
                // 建立委託物件
                PT04001 orderRequest = new PT04001();

                // 設置帳號資訊
                orderRequest.BrokerId = BrokerId;
                orderRequest.Account = Account;
                orderRequest.SubAccount = SubAccount;
                orderRequest.AgentId = AgentId;

                // 設置商品資訊
                orderRequest.Market = 'T';  // 台股
                orderRequest.StockID = signal.Symbol;

                // 設置買賣別
                char side;
                Security_OrdType ordType;

                switch (signal.Action)
                {
                    case TradeAction.OpenShort:
                        side = 'S';  // 賣出
                        // 根據 orderType 決定委託類別
                        if (orderType == OrderType.DayTradeShort)
                        {
                            ordType = Security_OrdType.OT_DAYTRADE;  // 現股當沖
                        }
                        else
                        {
                            ordType = Security_OrdType.OT_SELF;  // 融券
                        }
                        break;

                    case TradeAction.CloseShort:
                        side = 'B';  // 買進
                        if (orderType == OrderType.DayTradeShort)
                        {
                            ordType = Security_OrdType.OT_DAYTRADE;
                        }
                        else
                        {
                            ordType = Security_OrdType.OT_SELF;
                        }
                        break;

                    default:
                        OnLogMessage?.Invoke($"[交易服務] 不支援的交易動作: {signal.Action}");
                        return -1;
                }

                orderRequest.Side = side;
                orderRequest.OrderType = ordType;

                // 設置委託數量 (張數)
                int lots = signal.Volume / 1000;
                if (lots <= 0)
                {
                    OnLogMessage?.Invoke($"[交易服務] 數量不足一張: {signal.Volume} 股");
                    return -1;
                }
                orderRequest.OrderQtyN = lots.ToString();

                // 設置價格旗標
                switch (priceFlag)
                {
                    case PriceFlag.Market:
                        orderRequest.PriceFlagN = '1';  // 市價
                        orderRequest.PriceN = "0";
                        break;
                    case PriceFlag.Limit:
                        orderRequest.PriceFlagN = '2';  // 限價
                        orderRequest.PriceN = signal.Price.ToString("F2");
                        break;
                    case PriceFlag.MarketRange:
                        orderRequest.PriceFlagN = '3';  // 範圍市價
                        orderRequest.PriceN = signal.Price.ToString("F2");
                        break;
                }

                // 設置有效期別
                switch (timeInForce)
                {
                    case DayTradingSystem.TimeInForce.ROD:
                        orderRequest.TimeInForceN = 'R';
                        break;
                    case DayTradingSystem.TimeInForce.IOC:
                        orderRequest.TimeInForceN = 'I';
                        break;
                    case DayTradingSystem.TimeInForce.FOK:
                        orderRequest.TimeInForceN = 'F';
                        break;
                }

                // 送出委託
                long requestId = _tfcom.SendRequestAsync(orderRequest);

                // 建立 LiveOrder 追蹤
                var liveOrder = new LiveOrder(requestId, signal, strategySettings)
                {
                    ChaseAttempts = isChaseOrder ? 1 : 0
                };

                if (requestId > 0)
                {
                    _pendingOrdersByReqId.TryAdd(requestId, liveOrder);
                    string actionStr = signal.Action == TradeAction.OpenShort ? "開空" : "平空";
                    string priceStr = priceFlag == PriceFlag.Market ? "市價" : $"{signal.Price:F2}";
                    OnLogMessage?.Invoke($"[交易服務] 委託已送出 - {signal.Symbol} {actionStr} {lots}張 @ {priceStr}, ReqId={requestId}");
                    return requestId;
                }
                else
                {
                    liveOrder.UpdateStatus(LiveOrderStatus.Failed, $"委託請求失敗, 錯誤碼: {requestId}");
                    OnOrderUpdate?.Invoke(liveOrder);
                    OnLogMessage?.Invoke($"[交易服務] 委託送出失敗 - {signal.Symbol}, 錯誤碼={requestId}");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 下單例外: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// 取消委託
        /// </summary>
        public long CancelOrder(string orderNo)
        {
            if (!_isLoggedIn)
            {
                OnLogMessage?.Invoke("[交易服務] 取消委託失敗：尚未登入");
                return -1;
            }

            if (!_liveOrdersByOrderNo.TryGetValue(orderNo, out var liveOrder))
            {
                OnLogMessage?.Invoke($"[交易服務] 找不到委託: {orderNo}");
                return -1;
            }

            try
            {
                PT04002 cancelRequest = new PT04002();
                cancelRequest.BrokerId = liveOrder.BrokerId;
                cancelRequest.Account = liveOrder.Account;
                cancelRequest.SubAccount = SubAccount;
                cancelRequest.OrderNo = orderNo;

                long requestId = _tfcom.SendRequestAsync(cancelRequest);

                if (requestId > 0)
                {
                    OnLogMessage?.Invoke($"[交易服務] 取消委託已送出 - OrderNo={orderNo}, ReqId={requestId}");
                    return requestId;
                }
                else
                {
                    OnLogMessage?.Invoke($"[交易服務] 取消委託失敗 - OrderNo={orderNo}, 錯誤碼={requestId}");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 取消委託例外: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// 查詢庫存
        /// </summary>
        public void QueryInventory()
        {
            if (!_isLoggedIn)
            {
                OnLogMessage?.Invoke("[交易服務] 查詢庫存失敗：尚未登入");
                return;
            }

            try
            {
                PT04308 inventoryRequest = new PT04308();
                inventoryRequest.BrokerId = BrokerId;
                inventoryRequest.Account = Account;
                inventoryRequest.SubAccount = SubAccount;
                inventoryRequest.Market = "T";  // 台股

                long requestId = _tfcom.SendRequestAsync(inventoryRequest);

                if (requestId > 0)
                {
                    OnLogMessage?.Invoke($"[交易服務] 庫存查詢已送出, ReqId={requestId}");
                }
                else
                {
                    OnLogMessage?.Invoke($"[交易服務] 庫存查詢失敗, 錯誤碼={requestId}");
                }
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 查詢庫存例外: {ex.Message}");
            }
        }

        #region KGI API 回調處理

        private void OnGetStatus(object sender, COM_STATUS status, byte[] msg)
        {
            string message = _encoding.GetString(msg).TrimEnd('\0');
            OnLogMessage?.Invoke($"[交易服務] 狀態更新: {status} - {message}");

            switch (status)
            {
                case COM_STATUS.CONNECT_READY:
                    OnLogMessage?.Invoke("[交易服務] 連線就緒，準備登入...");
                    _tfcom.Login(_userId, _userPwd, ' ');
                    break;

                case COM_STATUS.LOGIN_READY:
                    _isLoggedIn = true;
                    OnLogMessage?.Invoke("[交易服務] 登入成功");
                    OnLoginStatusChanged?.Invoke(true, "登入成功");
                    break;

                case COM_STATUS.DISCONNECTED:
                case COM_STATUS.CONNECT_FAIL:
                case COM_STATUS.LOGIN_FAIL:
                    _isLoggedIn = false;
                    OnLogMessage?.Invoke($"[交易服務] 連線失敗: {status}");
                    OnLoginStatusChanged?.Invoke(false, $"連線失敗: {status}");
                    break;
            }
        }

        private void OnRcvMessage(object sender, PackageBase package)
        {
            try
            {
                switch (package.DT)
                {
                    case (ushort)DT.SECURITY_ORDER_REPORT:
                        HandleOrderReport((PT04010)package);
                        break;

                    case (ushort)DT.SECURITY_DEAL_REPORT:
                        HandleDealReport((PT04011)package);
                        break;

                    case (ushort)DT.QUERY_INVENTORY_SECURITY:
                        HandleInventoryReport((PT04308)package);
                        break;

                    default:
                        // 其他封包類型
                        break;
                }
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 處理封包錯誤: {ex.Message}");
            }
        }

        private void HandleOrderReport(PT04010 order)
        {
            OnOrderReportReceived?.Invoke(order);

            string cntn = order.CNTN?.Trim();
            string orderNo = order.OrderNo?.Trim();

            if (string.IsNullOrEmpty(cntn))
                return;

            LiveOrder liveOrder = null;

            // 先嘗試從 CNTN 查找
            if (!_liveOrdersByCntn.TryGetValue(cntn, out liveOrder))
            {
                // 嘗試從 RequestId 查找
                if (long.TryParse(cntn, out long reqId))
                {
                    if (_pendingOrdersByReqId.TryRemove(reqId, out liveOrder))
                    {
                        liveOrder.Cntn = cntn;
                        _liveOrdersByCntn.TryAdd(cntn, liveOrder);
                    }
                }
            }

            if (liveOrder == null)
            {
                OnLogMessage?.Invoke($"[交易服務] 警告: 收到未追蹤的委託回報, CNTN={cntn}. 將嘗試從回報中建立追蹤物件.");

                // 嘗試從回報中建立新的 LiveOrder
                liveOrder = new LiveOrder(long.TryParse(cntn, out long reqId) ? reqId : -1,
                                          new TradeSignal { Symbol = order.StockID?.Trim() },
                                          null); // settings 為 null，因為無法得知
                _liveOrdersByCntn.TryAdd(cntn, liveOrder);
            }

            // 更新 OrderNo
            if (!string.IsNullOrEmpty(orderNo))
            {
                liveOrder.OrderNo = orderNo;
                _liveOrdersByOrderNo.TryAdd(orderNo, liveOrder);
            }

            // 更新委託資訊
            liveOrder.BrokerId = order.BrokerId?.Trim();
            liveOrder.Account = order.Account?.Trim();
            liveOrder.OrderTime = order.ClientOrderTimeN?.Trim();
            liveOrder.TimeInForce = MapTimeInForce(order.TimeInForceN);
            liveOrder.PriceFlag = MapPriceFlag(order.PriceFlagN);
            liveOrder.ErrorCode = order.ErrCode?.Trim();
            liveOrder.ErrorMessage = order.ErrMsg?.Trim();

            // 解析剩餘數量
            int.TryParse(order.AfterQtyN, out int remainingQtyLots);

            // 更新狀態
            if (!string.IsNullOrEmpty(order.ErrCode) && order.ErrCode.Trim() != "0")
            {
                liveOrder.UpdateStatus(LiveOrderStatus.Failed, $"委託失敗: {order.ErrMsg}");
            }
            else if (order.OrderFunc == Security_OrdType.OT_CANCEL)
            {
                liveOrder.UpdateStatus(LiveOrderStatus.Cancelled, "手動或系統取消成功");
            }
            else if (remainingQtyLots == 0)
            {
                if (liveOrder.Status != LiveOrderStatus.FullyFilled)
                {
                    liveOrder.UpdateStatus(LiveOrderStatus.FullyFilled, "委託回報顯示完全成交");
                }
            }
            else
            {
                if (liveOrder.TotalFilledQty > 0)
                {
                    liveOrder.UpdateStatus(LiveOrderStatus.PartiallyFilled, $"部分成交, 剩餘 {remainingQtyLots} 張");
                }
                else
                {
                    liveOrder.UpdateStatus(LiveOrderStatus.Submitted, $"已送出至交易所, 尚有 {remainingQtyLots} 張");
                }
            }

            OnOrderUpdate?.Invoke(liveOrder);
        }

        private void HandleDealReport(PT04011 deal)
        {
            OnDealReportReceived?.Invoke(deal);

            string orderNo = deal.OrderNo?.Trim();
            if (string.IsNullOrEmpty(orderNo))
                return;

            if (!_liveOrdersByOrderNo.TryGetValue(orderNo, out var liveOrder))
            {
                OnLogMessage?.Invoke($"[交易服務] 警告: 收到未追蹤的成交回報, OrderNo={orderNo}");
                return;
            }

            int.TryParse(deal.DealQtyN, out int dealLots);
            decimal.TryParse(deal.PriceN, out decimal dealPrice);

            int dealQty = dealLots * 1000;

            liveOrder.LastDealQty = dealQty;
            liveOrder.LastDealPrice = dealPrice;
            liveOrder.TotalFilledQty += dealQty;

            if (liveOrder.TotalFilledQty > liveOrder.OriginalQty)
            {
                liveOrder.TotalFilledQty = liveOrder.OriginalQty;
            }

            // 計算平均成交價
            decimal.TryParse(deal.AvgPriceN, out decimal avgPrice);
            liveOrder.AvgFillPrice = avgPrice;

            if (liveOrder.RemainingQty > 0)
            {
                liveOrder.UpdateStatus(LiveOrderStatus.PartiallyFilled,
                    $"部分成交, 本次成交 {dealLots} 張 @ {dealPrice:F2}");
            }
            else
            {
                liveOrder.UpdateStatus(LiveOrderStatus.FullyFilled,
                    $"完全成交, 總計 {liveOrder.TotalFilledQty / 1000} 張, 均價 {avgPrice:F2}");
            }

            OnLogMessage?.Invoke($"[成交回報] {deal.StockID?.Trim()} {(deal.Side == 'S' ? "賣出" : "買進")} " +
                               $"{dealLots}張 @ {dealPrice:F2}, OrderNo={orderNo}");

            OnOrderUpdate?.Invoke(liveOrder);
        }

        private void HandleInventoryReport(PT04308 inventory)
        {
            try
            {
                if (inventory.Code != 0)
                {
                    OnLogMessage?.Invoke($"[交易服務] 庫存查詢失敗: Code={inventory.Code}, {inventory.CodeDesc}");
                    return;
                }

                lock (_inventoryLock)
                {
                    if (inventory.NowCount == 1)
                    {
                        _inventoryBuffer.Clear();
                    }

                    if (inventory.Detail != null)
                    {
                        for (int i = 0; i < inventory.Detail.Count(); i++)
                        {
                            _inventoryBuffer.Add(inventory.Detail[i]);
                        }
                    }

                    OnLogMessage?.Invoke($"[交易服務] 收到庫存回報 [{inventory.NowCount}/{inventory.TotalCount}]");

                    if (inventory.NowCount == inventory.TotalCount)
                    {
                        var inventoryList = new List<InventoryItem>();

                        foreach (var item in _inventoryBuffer)
                        {
                            try
                            {
                                int.TryParse(item.SpotSellableQtyN, out int canSellQty);
                                int.TryParse(item.SpotBuyableQtyN, out int canBuyQty);
                                decimal.TryParse(item.SpotAvgCost, out decimal avgCost);
                                decimal.TryParse(item.MarketValue, out decimal marketValue);

                                var invItem = new InventoryItem
                                {
                                    StockId = item.StockID?.Trim(),
                                    StockName = item.StockName?.Trim(),
                                    CanSellQty = canSellQty,
                                    CanBuyQty = canBuyQty,
                                    AvgCost = avgCost,
                                    MarketValue = marketValue,
                                    Market = item.Market
                                };

                                inventoryList.Add(invItem);
                            }
                            catch (Exception ex)
                            {
                                OnLogMessage?.Invoke($"[交易服務] 解析庫存項目錯誤: {ex.Message}");
                            }
                        }

                        OnLogMessage?.Invoke($"[交易服務] 庫存查詢完成, 共 {inventoryList.Count} 筆");
                        OnInventoryReceived?.Invoke(inventoryList);

                        _inventoryBuffer.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"[交易服務] 處理庫存回報錯誤: {ex.Message}");
            }
        }

        private string MapTimeInForce(char tif)
        {
            switch (tif)
            {
                case 'I': return "IOC";
                case 'F': return "FOK";
                case 'R': return "ROD";
                default: return "ROD";
            }
        }

        private string MapPriceFlag(char flag)
        {
            switch (flag)
            {
                case '1': return "市價";
                case '2': return "限價";
                default: return "限價";
            }
        }

        private void OnRcvServerTime(object sender, DateTime time, int quality)
        {
            OnServerTimeReceived?.Invoke(time.ToString("HH:mm:ss"));
        }

        private void OnRecoverStatus(object sender, string topic, RECOVER_STATUS status, uint count)
        {
            OnLogMessage?.Invoke($"[交易服務] 回補狀態: {topic} - {status} - {count}");
        }

        #endregion

        public void Dispose()
        {
            _tfcom?.Dispose();
        }
    }
}