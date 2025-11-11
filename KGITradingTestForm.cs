using Package;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DayTradingSystem
{
    public partial class KGITradingTestForm : Form
    {
        // 核心服務與管理器
        private readonly TradingService _tradingService;
        private readonly PositionManager _positionManager;

        // UI 相關的資料系結與快速查找
        private readonly BindingList<LiveOrder> _liveOrdersBindingList = new BindingList<LiveOrder>();
        private readonly Dictionary<long, LiveOrder> _liveOrderMapByReqId = new Dictionary<long, LiveOrder>();

        // [新增] 中台查詢計時器
        private System.Windows.Forms.Timer _inventoryQueryTimer;

        public KGITradingTestForm()
        {
            InitializeComponent();

            // 1. 初始化核心服務與管理器
            _tradingService = new TradingService();
            _positionManager = new PositionManager();

            // 2. 註冊核心事件
            _tradingService.OnLogMessage += AppendLog;
            _tradingService.OnLoginStatusChanged += HandleLoginStatusChanged;
            _tradingService.OnOrderUpdate += HandleOrderUpdate;
            _tradingService.OnDealReportReceived += HandleDealReport;

            // 3. 初始化UI
            SetupUI();

            // 4. [新增] 初始化自動查詢計時器
            SetupInventoryQueryTimer();
        }

        private void SetupUI()
        {
            // --- 綁定資料來源 ---
            dgvLiveOrders.DataSource = _liveOrdersBindingList;
            dgvPositions.DataSource = _positionManager.Positions;
            dgvTradeRecords.DataSource = _positionManager.TradeRecords;

            // --- [大幅修改] 詳細設定 DataGridView 欄位 (在途委託) ---
            dgvLiveOrders.AutoGenerateColumns = false;
            dgvLiveOrders.Columns.Clear();
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RequestId", HeaderText = "請求ID", Width = 80 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderNo", HeaderText = "委託書號", Width = 100 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Symbol", HeaderText = "代號", Width = 60 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Action", HeaderText = "動作", Width = 60 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "狀態", Width = 100 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OriginalQty", HeaderText = "原始量(股)", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalFilledQty", HeaderText = "總成交(股)", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RemainingQty", HeaderText = "剩餘量(股)", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "委託價", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" } });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AvgFillPrice", HeaderText = "均價", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" } });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TimeInForce", HeaderText = "條件", Width = 50 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PriceFlag", HeaderText = "價格類別", Width = 70 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderTime", HeaderText = "委託時間", Width = 90 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StatusMessage", HeaderText = "狀態訊息", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });


            // 當前部位 - [修改] 新增中台同步相關欄位
            dgvPositions.AutoGenerateColumns = false;
            dgvPositions.Columns.Clear();
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Symbol", HeaderText = "代號", Name = "Pos_Symbol", FillWeight = 8 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockName", HeaderText = "股票名稱", Name = "Pos_StockName", FillWeight = 12 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "本地數量", Name = "Pos_Quantity", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }, FillWeight = 8 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BrokerQuantity", HeaderText = "中台數量", Name = "Pos_BrokerQty", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }, FillWeight = 8 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AvgEntryPrice", HeaderText = "本地均價", Name = "Pos_AvgEntryPrice", DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }, FillWeight = 8 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BrokerAvgCost", HeaderText = "中台均價", Name = "Pos_BrokerAvgCost", DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }, FillWeight = 8 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnrealizedPnL", HeaderText = "未實現損益", Name = "Pos_UnrealizedPnL", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }, FillWeight = 12 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "狀態", Name = "Pos_Status", FillWeight = 8 });

            // 交易記錄
            dgvTradeRecords.AutoGenerateColumns = false;
            dgvTradeRecords.Columns.Clear();
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "時間", Name = "Trade_Time", DefaultCellStyle = new DataGridViewCellStyle { Format = "HH:mm:ss.fff" }, FillWeight = 12 });
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Symbol", HeaderText = "代號", Name = "Trade_Symbol", FillWeight = 8 });
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Action", HeaderText = "動作", Name = "Trade_Action", FillWeight = 8 });
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "數量", Name = "Trade_Quantity", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }, FillWeight = 8 });
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "價格", Name = "Trade_Price", DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }, FillWeight = 8 });
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Reason", HeaderText = "原因", Name = "Trade_Reason", FillWeight = 15 });
            dgvTradeRecords.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NetAmount", HeaderText = "淨額", Name = "Trade_NetAmount", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }, FillWeight = 10 });

            // --- 設定下拉選單 ---
            cmbAction.DataSource = Enum.GetValues(typeof(TradeAction));
            cmbTimeInForce.DataSource = Enum.GetValues(typeof(TimeInForce));
            cmbShortSaleType.DataSource = Enum.GetValues(typeof(ShortSaleType));
            cmbPriceFlag.DataSource = Enum.GetValues(typeof(PriceFlag));
            cmbTimeInForce.SelectedItem = TimeInForce.ROD;
            cmbAction.SelectedIndexChanged += CmbAction_SelectedIndexChanged;
        }

        // [新增] 設定自動查詢中台庫存的計時器
        private void SetupInventoryQueryTimer()
        {
            _inventoryQueryTimer = new System.Windows.Forms.Timer();
            _inventoryQueryTimer.Interval = 30000; // 每30秒自動查詢一次
            _inventoryQueryTimer.Tick += (sender, e) =>
            {
                if (_tradingService.IsLoggedIn)
                {
                    AppendLog("[自動查詢] 定期查詢中台庫存...");
                    _tradingService.QueryInventory();
                }
            };
            // 登入後自動啟動
        }

        #region 事件處理 (UI)

        private void CmbAction_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((TradeAction)cmbAction.SelectedItem == TradeAction.CloseShort)
            {
                cmbPriceFlag.SelectedItem = PriceFlag.Market;
                cmbTimeInForce.SelectedItem = TimeInForce.IOC;
                txtPrice.Text = "0";
                txtPrice.Enabled = false;
            }
            else
            {
                cmbPriceFlag.SelectedItem = PriceFlag.Limit;
                cmbTimeInForce.SelectedItem = TimeInForce.ROD;
                txtPrice.Enabled = true;
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!_tradingService.IsLoggedIn)
            {
                if (string.IsNullOrWhiteSpace(txtTradeIP.Text) || string.IsNullOrWhiteSpace(txtTradePort.Text) ||
                    string.IsNullOrWhiteSpace(txtTradeID.Text) || string.IsNullOrWhiteSpace(txtTradePwd.Text) ||
                    string.IsNullOrWhiteSpace(txtTradeBrokerID.Text) || string.IsNullOrWhiteSpace(txtTradeAccount.Text))
                {
                    MessageBox.Show("所有連線欄位皆為必填", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!ushort.TryParse(txtTradePort.Text, out var port))
                {
                    MessageBox.Show("Port 格式錯誤", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _tradingService.SetConnectionParams(txtTradeIP.Text, port, txtTradeID.Text, txtTradePwd.Text);
                _tradingService.SetAccountInfo(txtTradeBrokerID.Text, txtTradeAccount.Text);
                _tradingService.ConnectAndLogin();
            }
            else
            {
                _tradingService.Logout();
                _inventoryQueryTimer.Stop(); // 登出時停止定時查詢
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!_tradingService.IsLoggedIn) { AppendLog("下單失敗：尚未連線。"); return; }

            // --- 核心邏輯：從UI計算下單數量 ---
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || (cmbPriceFlag.SelectedItem.ToString() == "Limit" && price <= 0))
            {
                AppendLog("下單失敗：請為限價單輸入有效的正數委託價格。");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                AppendLog("下單失敗：請輸入有效的股數。");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSymbol.Text))
            {
                AppendLog("下單失敗：請輸入股票代號。");
                return;
            }

            decimal capital = numCapital.Value;
            var signal = new TradeSignal
            {
                Symbol = txtSymbol.Text.Trim().ToUpper(),
                Action = (TradeAction)cmbAction.SelectedItem,
                Time = DateTime.Now,
                Reason = "手動測試下單",
                Volume = quantity,
                Price = price
            };

            var settings = new StrategyStatus
            {
                Symbol = signal.Symbol,
                CapitalAllocation = numCapital.Value,
                ShortSaleType = (ShortSaleType)cmbShortSaleType.SelectedItem,
                EntryTimeInForce = (TimeInForce)cmbTimeInForce.SelectedItem,
                ChasePartialFills = chkChasePartialFills.Checked,
                MaxChaseAttempts = (int)numMaxChaseAttempts.Value
            };

            OrderType orderType = OrderType.Ordinary;
            if (signal.Action == TradeAction.OpenShort)
            {
                orderType = settings.ShortSaleType == ShortSaleType.SelfShort ? OrderType.SelfShort : OrderType.DayTradeShort;
            }

            AppendLog($"送出委託: {signal.Symbol} {signal.Action} {signal.Volume}股 @ {signal.Price} (由資金 {capital:N0} 計算得出)");
            _tradingService.PlaceOrder(signal, orderType, (PriceFlag)cmbPriceFlag.SelectedItem, settings.EntryTimeInForce, settings);
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (dgvLiveOrders.SelectedRows.Count == 0) { AppendLog("請先在表格中選擇一筆要取消的委託。"); return; }

            var selectedOrder = dgvLiveOrders.SelectedRows[0].DataBoundItem as LiveOrder;
            if (selectedOrder == null) return;

            if (selectedOrder.Status == LiveOrderStatus.FullyFilled || selectedOrder.Status == LiveOrderStatus.Cancelled || selectedOrder.Status == LiveOrderStatus.Failed)
            {
                AppendLog($"無法取消委託: 書號 {selectedOrder.OrderNo} 狀態為 {selectedOrder.Status}，已是終結狀態。");
                return;
            }

            AppendLog($"準備取消委託: 書號 {selectedOrder.OrderNo}");
            _tradingService.CancelOrder(selectedOrder);
        }

        // [新增] 手動查詢中台庫存按鈕
        private void btnQueryInventory_Click(object sender, EventArgs e)
        {
            if (!_tradingService.IsLoggedIn)
            {
                AppendLog("查詢失敗：尚未連線。");
                return;
            }

            string symbol = txtSymbol.Text.Trim().ToUpper();
            AppendLog($"[手動查詢] 查詢中台庫存: {(string.IsNullOrEmpty(symbol) ? "全部" : symbol)}");
            _tradingService.QueryInventory(symbol);
        }

        // [新增] 切換自動查詢
        private void chkAutoQueryInventory_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoQueryInventory.Checked && _tradingService.IsLoggedIn)
            {
                _inventoryQueryTimer.Start();
                AppendLog("[自動查詢] 已啟動定期中台庫存查詢(每30秒)");
            }
            else
            {
                _inventoryQueryTimer.Stop();
                AppendLog("[自動查詢] 已停止定期中台庫存查詢");
            }
        }

        private void chkChasePartialFills_CheckedChanged(object sender, EventArgs e)
        {
            numMaxChaseAttempts.Enabled = chkChasePartialFills.Checked;
        }

        private void KGITradingTestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _inventoryQueryTimer?.Stop();
            _inventoryQueryTimer?.Dispose();
            _tradingService.Logout();
        }
        #endregion

        #region TradingService 核心事件處理

        private void HandleLoginStatusChanged(bool isLoggedIn, string message)
        {
            SafeUIUpdate(() =>
            {
                if (isLoggedIn)
                {
                    lblConnectionStatus.Text = "交易: 已連線";
                    lblConnectionStatus.ForeColor = Color.Green;
                    btnConnect.Text = "中斷連線";
                    grpOrderEntry.Enabled = true;

                    // [新增] 登入後根據設定啟動自動查詢
                    if (chkAutoQueryInventory.Checked)
                    {
                        _inventoryQueryTimer.Start();
                    }
                }
                else
                {
                    lblConnectionStatus.Text = $"交易: {message}";
                    lblConnectionStatus.ForeColor = Color.Red;
                    btnConnect.Text = "連線";
                    grpOrderEntry.Enabled = false;
                    _inventoryQueryTimer.Stop();
                }
            });
        }

        // [大幅修改] 更新委託回報的處理方式
        private void HandleOrderUpdate(LiveOrder updatedOrder)
        {
            SafeUIUpdate(() =>
            {
                if (_liveOrderMapByReqId.TryGetValue(updatedOrder.RequestId, out var existingOrder))
                {
                    // 使用反射或手動更新所有欄位，確保UI綁定能正確刷新
                    existingOrder.Cntn = updatedOrder.Cntn;
                    existingOrder.OrderNo = updatedOrder.OrderNo;
                    existingOrder.TotalFilledQty = updatedOrder.TotalFilledQty;
                    existingOrder.Status = updatedOrder.Status;
                    existingOrder.StatusMessage = updatedOrder.StatusMessage;
                    existingOrder.LastUpdateTime = updatedOrder.LastUpdateTime;
                    existingOrder.BrokerId = updatedOrder.BrokerId;
                    existingOrder.Account = updatedOrder.Account;
                    existingOrder.OrderTime = updatedOrder.OrderTime;
                    existingOrder.TimeInForce = updatedOrder.TimeInForce;
                    existingOrder.PriceFlag = updatedOrder.PriceFlag;
                    existingOrder.ErrorCode = updatedOrder.ErrorCode;
                    existingOrder.ErrorMessage = updatedOrder.ErrorMessage;
                    existingOrder.LastDealPrice = updatedOrder.LastDealPrice;
                    existingOrder.LastDealQty = updatedOrder.LastDealQty;
                    existingOrder.AvgFillPrice = updatedOrder.AvgFillPrice;

                    var index = _liveOrdersBindingList.IndexOf(existingOrder);
                    if (index >= 0)
                    {
                        _liveOrdersBindingList.ResetItem(index);
                    }
                }
                else
                {
                    _liveOrderMapByReqId.Add(updatedOrder.RequestId, updatedOrder);
                    _liveOrdersBindingList.Insert(0, updatedOrder); // 改用Insert(0,...)讓新單顯示在最上面
                }

                // [新增] 更新彙總資訊
                UpdateSummaryDisplay();
            });
        }


        private void HandleDealReport(PT04011 dealReport)
        {
            SafeUIUpdate(() =>
            {
                AppendLog($"[成交回報] {dealReport.StockID.Trim()} {(dealReport.Side == 'S' ? "賣出" : "買進")} 成交在 {dealReport.PriceN}, 數量: {dealReport.DealQtyN}張, 書號: {dealReport.OrderNo.Trim()}");
                _positionManager.ProcessDealReport(dealReport, dealReport.StockID.Trim(), "手動測試成交");

                // [新增] 更新彙總資訊
                UpdateSummaryDisplay();
            });
        }

        // [新增] 處理中台庫存回報
        private void HandleInventoryReport(List<PT04310_1> inventoryList)
        {
            SafeUIUpdate(() =>
            {
                AppendLog($"[中台庫存] 收到庫存回報，共 {inventoryList.Count} 筆");
                _positionManager.ProcessInventoryReport(inventoryList);

                // [新增] 更新彙總資訊
                UpdateSummaryDisplay();
            });
        }

        // [新增] 更新彙總顯示
        private void UpdateSummaryDisplay()
        {
            var summary = _positionManager.GetPositionSummary();

            lblPositionCount.Text = $"部位數: {summary.OpenPositions}";
            lblSyncStatus.Text = $"同步: {summary.SyncedPositions} / 未同步: {summary.UnsyncedPositions}";
            lblUnrealizedPnL.Text = $"未實現: {summary.TotalUnrealizedPnL:N0}";
            lblRealizedPnL.Text = $"已實現: {summary.TotalRealizedPnL:N0}";
            lblNetPnL.Text = $"淨損益: {summary.NetPnL:N0}";

            // 根據損益設定顏色
            lblNetPnL.ForeColor = summary.NetPnL >= 0 ? Color.Green : Color.Red;
            lblUnrealizedPnL.ForeColor = summary.TotalUnrealizedPnL >= 0 ? Color.Green : Color.Red;
            lblRealizedPnL.ForeColor = summary.TotalRealizedPnL >= 0 ? Color.Green : Color.Red;
        }

        private void AppendLog(string message)
        {
            SafeUIUpdate(() =>
            {
                txtLogs.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}");
                txtLogs.ScrollToCaret();
            });
        }

        private void SafeUIUpdate(Action action)
        {
            if (InvokeRequired)
            {
                Invoke(action);
            }
            else
            {
                action();
            }
        }
        #endregion
    }
}