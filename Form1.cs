// Form1_Fixed.cs - 完整修正版主程式
using Intelligence;
using Package;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DayTradingSystem
{
    public partial class AutoTradingMainForm : Form
    {
        #region INI 檔案處理 API
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        private readonly string _iniFilePath = Path.Combine(Application.StartupPath, "AutoTradeQuoteMgr.ini");
        private string SessionStateFilePath => Path.Combine(Application.StartupPath, $"TradingState_{DateTime.Now:yyyyMMdd}.json");
        #endregion

        #region 核心變數與屬性
        private Intelligence.QuoteCom quoteCom = null;
        private bool _isKgiConnected = false;
        private bool _isMonitoringStarted = false;

        private string _gatewayIP = "quoteapi.kgi.com.tw";
        private int _gatewayPort = 443;
        private string _sourceId = "";
        private string _token = "";
        #endregion

        #region 交易核心變數
        private TradingService _tradingService;
        private bool _isTradeServiceConnected = false;

        private string _tradeServerIP = "10.4.99.71";
        private int _tradeServerPort = 8000;
        private string _tradeBrokerID = "";
        private string _tradeAccount = "";
        #endregion

        private List<string> _watchList = new List<string>();

        // [修正] 只使用增強型開盤做空策略
        private Dictionary<string, EnhancedOpenShortStrategy> _strategyInstances = new Dictionary<string, EnhancedOpenShortStrategy>();
        private Dictionary<string, MonitoredStock> _stockDataCache = new Dictionary<string, MonitoredStock>();
        private Dictionary<string, EnhancedStrategyConfig> _enhancedConfigs = new Dictionary<string, EnhancedStrategyConfig>();

        private PositionManager _positionManager;

        private readonly BindingList<MonitoredStock> _monitoredStocks = new BindingList<MonitoredStock>();
        private readonly BindingList<StrategyStatus> _strategyStatusList = new BindingList<StrategyStatus>();
        private readonly BindingList<TradeSignalRecord> _signalHistory = new BindingList<TradeSignalRecord>();
        private readonly BindingList<SystemLog> _systemLogs = new BindingList<SystemLog>();

        private BlockingCollection<PackageBase> _packetQueue = new BlockingCollection<PackageBase>();
        private Task _packetProcessingTask;
        private CancellationTokenSource _cancellationTokenSource;

        private DateTime _lastTickReceived = DateTime.MinValue;
        private int _ticksReceivedCount = 0;

        private Image _greenLight;
        private Image _redLight;

        private System.Windows.Forms.Timer _candlestickRefreshTimer;

        #region 初始化與表單事件

        public AutoTradingMainForm()
        {
            InitializeComponent();

            // 啟用 DataGridView 雙緩衝
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null,
                this.dgvMarketData,
                new object[] { true });

            InitializePositionManager();
            LoadStatusLightImages();
            SetupCandlestickRefreshTimer();
        }

        private void AutoTradingMainForm_Load(object sender, EventArgs e)
        {
            LoadConfigurationFromINI();
            InitializeDataGrids();
            InitializeSystemStatus();

            WriteLog("自動交易系統啟動", SystemLogLevel.Info);
            WriteLog("本系統使用增強型開盤做空策略，支援分批鋪單", SystemLogLevel.Info);

            if (CheckAndLoadSessionState())
            {
                WriteLog("已成功從檔案恢復上次的交易狀態", SystemLogLevel.Info);
                MessageBox.Show("已成功恢復上次的交易狀態。\n請連接行情和交易服務，然後啟動監控以繼續。",
                    "狀態恢復成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            UpdatePositionSummary();
        }

        private void LoadConfigurationFromINI()
        {
            StringBuilder sb = new StringBuilder(255);

            // 行情 Gateway 設定
            GetPrivateProfileString("Setting", "KGIIP", "quoteapi.kgi.com.tw", sb, 255, _iniFilePath);
            _gatewayIP = sb.ToString();

            GetPrivateProfileString("Setting", "KGIPort", "443", sb, 255, _iniFilePath);
            int.TryParse(sb.ToString(), out _gatewayPort);

            GetPrivateProfileString("Setting", "SourceId", "", sb, 255, _iniFilePath);
            _sourceId = sb.ToString();
            txtKGIID.Text = _sourceId;

            GetPrivateProfileString("Setting", "Token", "", sb, 255, _iniFilePath);
            _token = sb.ToString();
            txtKGIPwd.Text = _token;

            lblGatewayAddress.Text = $"Gateway: {_gatewayIP}:{_gatewayPort}";
            WriteLog($"行情配置載入完成 - Gateway: {_gatewayIP}:{_gatewayPort}", SystemLogLevel.Info);

            // 交易服務設定
            GetPrivateProfileString("TradeSetting", "TradeIP", "10.4.99.71", sb, 255, _iniFilePath);
            _tradeServerIP = sb.ToString();
            txtTradeIP.Text = _tradeServerIP;

            GetPrivateProfileString("TradeSetting", "TradePort", "8000", sb, 255, _iniFilePath);
            int.TryParse(sb.ToString(), out _tradeServerPort);
            txtTradePort.Text = _tradeServerPort.ToString();

            GetPrivateProfileString("TradeSetting", "TradeBrokerID", "", sb, 255, _iniFilePath);
            _tradeBrokerID = sb.ToString();
            txtTradeBrokerID.Text = _tradeBrokerID;

            GetPrivateProfileString("TradeSetting", "TradeAccount", "", sb, 255, _iniFilePath);
            _tradeAccount = sb.ToString();
            txtTradeAccount.Text = _tradeAccount;

            GetPrivateProfileString("TradeSetting", "TradeUserID", "", sb, 255, _iniFilePath);
            txtTradeID.Text = sb.ToString();

            GetPrivateProfileString("TradeSetting", "TradeUserPwd", "", sb, 255, _iniFilePath);
            txtTradePwd.Text = sb.ToString();

            WriteLog($"交易配置載入完成", SystemLogLevel.Info);
        }

        private void InitializeDataGrids()
        {
            // 設定市場數據 DataGridView
            dgvMarketData.DataSource = _monitoredStocks;
            dgvMarketData.AutoGenerateColumns = false;
            dgvMarketData.AllowUserToAddRows = false;
            dgvMarketData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMarketData.MultiSelect = false;
            dgvMarketData.ReadOnly = true;

            // 添加 K 線列
            var candleColumn = new CandlestickColumn();
            candleColumn.Name = "Candlestick";
            candleColumn.HeaderText = "K線";
            candleColumn.Width = 60;
            dgvMarketData.Columns.Add(candleColumn);

            // 設定策略狀態 DataGridView
            dgvStrategyStatus.DataSource = _strategyStatusList;
            dgvStrategyStatus.AutoGenerateColumns = false;
            dgvStrategyStatus.AllowUserToAddRows = false;
            dgvStrategyStatus.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStrategyStatus.MultiSelect = false;

            // 設定訊號歷史 DataGridView
            dgvSignalHistory.DataSource = _signalHistory;
            dgvSignalHistory.AutoGenerateColumns = false;
            dgvSignalHistory.AllowUserToAddRows = false;
            dgvSignalHistory.ReadOnly = true;

            // 設定系統日誌 DataGridView
            dgvSystemLog.DataSource = _systemLogs;
            dgvSystemLog.AutoGenerateColumns = false;
            dgvSystemLog.AllowUserToAddRows = false;
            dgvSystemLog.ReadOnly = true;

            // 設定部位管理 DataGridView
            dgvPositions.DataSource = _positionManager.Positions;
            dgvPositions.AutoGenerateColumns = false;
            dgvPositions.AllowUserToAddRows = false;
        }

        private void InitializeSystemStatus()
        {
            lblKgiStatus.Text = "行情: 未連線";
            lblKgiStatus.ForeColor = Color.Red;
            lblKgiStatus.Image = _redLight;

            lblTradeStatus.Text = "交易: 未連線";
            lblTradeStatus.ForeColor = Color.Red;
            lblTradeStatus.Image = _redLight;

            lblMonitoringStatus.Text = "監控: 未啟動";
            lblMonitoringStatus.ForeColor = Color.Gray;

            lblStrategyStatus.Text = "策略: 未初始化";
            lblStrategyStatus.ForeColor = Color.Gray;
        }

        private void InitializePositionManager()
        {
            _positionManager = new PositionManager();
            _positionManager.OnLog += (msg) => WriteLog(msg, SystemLogLevel.Info);
        }

        private void LoadStatusLightImages()
        {
            _greenLight = CreateStatusLight(Color.LimeGreen);
            _redLight = CreateStatusLight(Color.Red);
        }

        private Image CreateStatusLight(Color color)
        {
            var bitmap = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, 16, 16), color, Color.FromArgb(128, color), 45f))
                {
                    g.FillEllipse(brush, 2, 2, 12, 12);
                }
                g.DrawEllipse(Pens.DarkGray, 2, 2, 12, 12);
            }
            return bitmap;
        }

        #endregion

        #region 行情連線處理

        private async void btnConnectKGI_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isKgiConnected)
                {
                    await Task.Run(() => DisconnectFromKGI());
                }
                else
                {
                    await Task.Run(() => ConnectToKGI());
                }
            }
            catch (Exception ex)
            {
                WriteLog($"KGI 連線操作失敗: {ex.Message}", SystemLogLevel.Error);
                MessageBox.Show($"操作失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConnectToKGI()
        {
            try
            {
                string sourceId = txtKGIID.Text.Trim();
                string token = txtKGIPwd.Text.Trim();

                if (string.IsNullOrEmpty(sourceId) || string.IsNullOrEmpty(token))
                {
                    MessageBox.Show("請輸入 Source ID 和 Token", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _sourceId = sourceId;
                _token = token;

                WriteLog($"準備連接到 KGI 行情服務器: {_gatewayIP}:{_gatewayPort}", SystemLogLevel.Info);

                // 創建 QuoteCom 物件
                quoteCom = new QuoteCom(_gatewayIP, (ushort)_gatewayPort, _sourceId, _token);

                // 設定事件處理
                quoteCom.OnGetStatus += QuoteCom_OnGetStatus;
                quoteCom.OnRcvMessage += QuoteCom_OnRcvMessage;
                quoteCom.OnRcvServerTime += QuoteCom_OnRcvServerTime;
                quoteCom.OnRecoverStatus += QuoteCom_OnRecoverStatus;

                // 連線
                quoteCom.Connect(_gatewayIP, (ushort)_gatewayPort);

                WriteLog("行情連線請求已送出，等待回應...", SystemLogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteLog($"連接 KGI 失敗: {ex.Message}", SystemLogLevel.Error);
                MessageBox.Show($"連接失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisconnectFromKGI()
        {
            try
            {
                if (quoteCom != null)
                {
                    quoteCom.Logout();
                    quoteCom.Dispose();
                    quoteCom = null;
                }

                _isKgiConnected = false;
                UpdateKgiConnectionStatus(false, "已斷線");
                WriteLog("已斷開與 KGI 的連接", SystemLogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteLog($"斷開連接時發生錯誤: {ex.Message}", SystemLogLevel.Error);
            }
        }

        private void QuoteCom_OnGetStatus(object sender, COM_STATUS status, byte[] msg)
        {
            SafeUIUpdate(() =>
            {
                switch (status)
                {
                    case COM_STATUS.CONNECT_READY:
                        WriteLog("行情連線成功，準備登入...", SystemLogLevel.Info);
                        // 自動登入
                        quoteCom.Login(_sourceId, _token, ' ');
                        break;

                    case COM_STATUS.CONNECT_FAIL:
                        WriteLog("行情連線失敗", SystemLogLevel.Error);
                        UpdateKgiConnectionStatus(false, "連線失敗");
                        break;

                    case COM_STATUS.LOGIN_READY:
                        WriteLog("行情登入成功", SystemLogLevel.Info);
                        _isKgiConnected = true;
                        UpdateKgiConnectionStatus(true, "已連線");

                        // 保存設定
                        WritePrivateProfileString("Setting", "SourceId", _sourceId, _iniFilePath);
                        WritePrivateProfileString("Setting", "Token", _token, _iniFilePath);
                        break;

                    case COM_STATUS.LOGIN_FAIL:
                    case COM_STATUS.LOGIN_UNKNOW:
                        WriteLog($"行情登入失敗: {status}", SystemLogLevel.Error);
                        UpdateKgiConnectionStatus(false, "登入失敗");
                        break;

                    case COM_STATUS.DISCONNECTED:
                        WriteLog("行情連線已斷開", SystemLogLevel.Warning);
                        _isKgiConnected = false;
                        UpdateKgiConnectionStatus(false, "連線中斷");
                        break;

                    case COM_STATUS.HEART_BEAT:
                        // 心跳，正常運作
                        break;
                }
            });
        }

        private void QuoteCom_OnRcvMessage(object sender, PackageBase package)
        {
            if (package == null)
                return;

            // 將封包加入佇列處理
            _packetQueue.Add(package);
        }

        private void QuoteCom_OnRcvServerTime(object sender, DateTime time, int quality)
        {
            SafeUIUpdate(() =>
            {
                lblServerTime.Text = $"伺服器時間: {time:HH:mm:ss}";
            });
        }

        private void QuoteCom_OnRecoverStatus(object sender, string topic, RECOVER_STATUS status, uint count)
        {
            WriteLog($"[回補] {topic} - {status} - {count}", SystemLogLevel.Debug);
        }

        private void UpdateKgiConnectionStatus(bool connected, string message)
        {
            SafeUIUpdate(() =>
            {
                _isKgiConnected = connected;
                lblKgiStatus.Text = $"行情: {message}";
                lblKgiStatus.ForeColor = connected ? Color.Green : Color.Red;
                lblKgiStatus.Image = connected ? _greenLight : _redLight;
                btnConnectKGI.Text = connected ? "斷開行情" : "連接行情";
            });
        }

        #endregion

        #region 交易服務處理

        private async void btnConnectTrade_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isTradeServiceConnected)
                {
                    await Task.Run(() => DisconnectFromTradeService());
                }
                else
                {
                    await Task.Run(() => ConnectToTradeService());
                }
            }
            catch (Exception ex)
            {
                WriteLog($"交易服務連線操作失敗: {ex.Message}", SystemLogLevel.Error);
                MessageBox.Show($"操作失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConnectToTradeService()
        {
            try
            {
                string ip = txtTradeIP.Text.Trim();
                string portStr = txtTradePort.Text.Trim();
                string brokerId = txtTradeBrokerID.Text.Trim();
                string account = txtTradeAccount.Text.Trim();
                string userId = txtTradeID.Text.Trim();
                string pwd = txtTradePwd.Text.Trim();

                if (!ushort.TryParse(portStr, out ushort port))
                {
                    MessageBox.Show("連接埠格式錯誤", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(pwd))
                {
                    MessageBox.Show("請輸入交易帳號和密碼", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 初始化交易服務
                if (_tradingService == null)
                {
                    _tradingService = new TradingService();
                    _tradingService.OnLogMessage += (msg) => WriteLog(msg, SystemLogLevel.Info);
                    _tradingService.OnLoginStatusChanged += TradingService_OnLoginStatusChanged;
                    _tradingService.OnDealReportReceived += TradingService_OnDealReportReceived;
                    _tradingService.OnOrderUpdate += TradingService_OnOrderUpdate;
                }

                _tradingService.SetConnectionParams(ip, port, userId, pwd);
                _tradingService.SetAccountInfo(brokerId, account);

                _tradeServerIP = ip;
                _tradeServerPort = port;
                _tradeBrokerID = brokerId;
                _tradeAccount = account;

                WriteLog($"準備連接到交易服務器: {ip}:{port}", SystemLogLevel.Info);
                _tradingService.ConnectAndLogin();

                // 保存設定
                WritePrivateProfileString("TradeSetting", "TradeIP", ip, _iniFilePath);
                WritePrivateProfileString("TradeSetting", "TradePort", port.ToString(), _iniFilePath);
                WritePrivateProfileString("TradeSetting", "TradeBrokerID", brokerId, _iniFilePath);
                WritePrivateProfileString("TradeSetting", "TradeAccount", account, _iniFilePath);
                WritePrivateProfileString("TradeSetting", "TradeUserID", userId, _iniFilePath);
                WritePrivateProfileString("TradeSetting", "TradeUserPwd", pwd, _iniFilePath);
            }
            catch (Exception ex)
            {
                WriteLog($"連接交易服務失敗: {ex.Message}", SystemLogLevel.Error);
                MessageBox.Show($"連接失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisconnectFromTradeService()
        {
            try
            {
                _tradingService?.Logout();
                _isTradeServiceConnected = false;
                UpdateTradeConnectionStatus(false, "已斷線");
                WriteLog("已斷開交易服務連接", SystemLogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteLog($"斷開交易服務時發生錯誤: {ex.Message}", SystemLogLevel.Error);
            }
        }

        private void TradingService_OnLoginStatusChanged(bool success, string message)
        {
            SafeUIUpdate(() =>
            {
                _isTradeServiceConnected = success;
                UpdateTradeConnectionStatus(success, success ? "已連線" : message);

                if (success)
                {
                    WriteLog("交易服務登入成功", SystemLogLevel.Info);
                }
                else
                {
                    WriteLog($"交易服務登入失敗: {message}", SystemLogLevel.Error);
                }
            });
        }

        private void TradingService_OnOrderUpdate(LiveOrder order)
        {
            SafeUIUpdate(() =>
            {
                WriteLog($"[委託更新] {order.Symbol} RequestId={order.RequestId}, " +
                        $"Status={order.Status}, {order.StatusMessage}", SystemLogLevel.Info);

                // 通知策略更新
                if (_strategyInstances.TryGetValue(order.Symbol, out var strategy))
                {
                    strategy.OnOrderUpdate(order);
                }

                // 更新部位管理
                _positionManager.OnOrderUpdate(order);
            });
        }

        private void TradingService_OnDealReportReceived(PT04011 deal)
        {
            SafeUIUpdate(() =>
            {
                string stockId = deal.StockID?.Trim();
                decimal.TryParse(deal.PriceN, out decimal price);
                int.TryParse(deal.DealQtyN, out int qtyLots);
                int qty = qtyLots * 1000;

                WriteLog($"[成交回報] {stockId} {qty}股 @ {price:F2}", SystemLogLevel.Info);

                // 通知策略更新
                if (_strategyInstances.TryGetValue(stockId, out var strategy))
                {
                    strategy.OnDealReport(deal.OrderNo?.Trim(), price, qty, DateTime.Now);
                }

                // 更新部位管理
                _positionManager.OnDealReport(deal);
            });
        }

        private void UpdateTradeConnectionStatus(bool connected, string message)
        {
            SafeUIUpdate(() =>
            {
                lblTradeStatus.Text = $"交易: {message}";
                lblTradeStatus.ForeColor = connected ? Color.Green : Color.Red;
                lblTradeStatus.Image = connected ? _greenLight : _redLight;
                btnConnectTrade.Text = connected ? "斷開交易" : "連接交易";
            });
        }

        #endregion

        #region 選股與監控管理

        private void btnLoadWatchList_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                ofd.Title = "選擇選股清單";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadWatchListFromFile(ofd.FileName);
                }
            }
        }

        private void LoadWatchListFromFile(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                _watchList.Clear();
                _monitoredStocks.Clear();
                _strategyStatusList.Clear();

                foreach (var line in lines)
                {
                    var parts = line.Trim().Split(new[] { ',', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 0)
                    {
                        string symbol = parts[0].Trim();
                        if (!string.IsNullOrEmpty(symbol) && !_watchList.Contains(symbol))
                        {
                            _watchList.Add(symbol);

                            // 添加到監控清單
                            var stock = new MonitoredStock
                            {
                                Symbol = symbol,
                                Name = parts.Length > 1 ? parts[1] : symbol
                            };
                            _monitoredStocks.Add(stock);
                            _stockDataCache[symbol] = stock;

                            // 創建預設策略配置
                            var config = CreateDefaultStrategyConfig();
                            _enhancedConfigs[symbol] = config;

                            // 添加策略狀態
                            var strategyStatus = new StrategyStatus
                            {
                                Symbol = symbol,
                                StrategyName = "增強型開盤做空",
                                Status = "等待啟動",
                                IsActive = false,
                                CapitalAllocation = config.CapitalAllocation,
                                ShortSaleType = config.ShortSaleType,
                                EntryTimeInForce = config.EntryTimeInForce
                            };
                            _strategyStatusList.Add(strategyStatus);
                        }
                    }
                }

                WriteLog($"載入選股清單完成，共 {_watchList.Count} 檔股票", SystemLogLevel.Info);
                UpdateStrategyStatusDisplay();
            }
            catch (Exception ex)
            {
                WriteLog($"載入選股清單失敗: {ex.Message}", SystemLogLevel.Error);
                MessageBox.Show($"載入失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private EnhancedStrategyConfig CreateDefaultStrategyConfig()
        {
            return new EnhancedStrategyConfig
            {
                CapitalAllocation = 1000000m,
                ShortSaleType = ShortSaleType.DayTradeShort,
                EntryTimeInForce = TimeInForce.ROD,

                BatchEntry = new BatchEntryConfig
                {
                    Enabled = true,
                    PriceStepPercent = 0.5m,
                    LotsPerStep = 1,
                    MaxTotalLots = 10,
                    MaxRisePercent = 5.0m,
                    AutoCancelTime = new TimeSpan(9, 30, 0),
                    StartTime = new TimeSpan(9, 0, 10),
                    EndTime = new TimeSpan(9, 5, 0)
                },

                StopLoss = new StopLossConfig
                {
                    Enabled = true,
                    TriggerPercent = 9.0m,
                    UseMarketOrder = true
                },

                BatchExit = new BatchExitConfig
                {
                    Enabled = true,
                    StartTime = new TimeSpan(13, 20, 0),
                    EndTime = new TimeSpan(13, 25, 0),
                    BatchCount = 2,
                    IntervalSeconds = 30,
                    TriggerPercent = 0m
                }
            };
        }

        private async void btnStartMonitoring_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isMonitoringStarted)
                {
                    await StopMonitoringAsync();
                }
                else
                {
                    StartMonitoring();
                }
            }
            catch (Exception ex)
            {
                WriteLog($"監控操作失敗: {ex.Message}", SystemLogLevel.Error);
                MessageBox.Show($"操作失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartMonitoring()
        {
            if (!_isKgiConnected)
            {
                MessageBox.Show("請先連接行情服務", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_watchList.Count == 0)
            {
                MessageBox.Show("請先載入選股清單", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 啟動封包處理執行緒
            _cancellationTokenSource = new CancellationTokenSource();
            _packetProcessingTask = Task.Run(() => ProcessPacketQueue(_cancellationTokenSource.Token));

            // 訂閱股票行情
            foreach (var symbol in _watchList)
            {
                // 訂閱逐筆成交 (PI31001)
                quoteCom.SubQuote(symbol, DT.QUOTE_STOCK_MATCH1);

                // 訂閱五檔報價 (PI31002)
                quoteCom.SubQuote(symbol, DT.QUOTE_STOCK_DEPTH1);

                WriteLog($"已訂閱 {symbol} 的逐筆成交和五檔報價", SystemLogLevel.Info);
            }

            _isMonitoringStarted = true;
            UpdateMonitoringStatus(true);
            WriteLog("監控已啟動", SystemLogLevel.Info);
        }

        private async Task StopMonitoringAsync()
        {
            // 停止策略
            foreach (var strategy in _strategyInstances.Values)
            {
                strategy.ResetDailyState();
            }

            // 取消訂閱
            foreach (var symbol in _watchList)
            {
                quoteCom?.UnSubQuote(symbol, DT.QUOTE_STOCK_MATCH1);
                quoteCom?.UnSubQuote(symbol, DT.QUOTE_STOCK_DEPTH1);
            }

            // 停止封包處理
            _cancellationTokenSource?.Cancel();
            if (_packetProcessingTask != null)
            {
                await _packetProcessingTask;
            }

            _isMonitoringStarted = false;
            UpdateMonitoringStatus(false);
            WriteLog("監控已停止", SystemLogLevel.Info);
        }

        private void UpdateMonitoringStatus(bool isMonitoring)
        {
            SafeUIUpdate(() =>
            {
                lblMonitoringStatus.Text = isMonitoring ? "監控: 運行中" : "監控: 未啟動";
                lblMonitoringStatus.ForeColor = isMonitoring ? Color.Green : Color.Gray;
                btnStartMonitoring.Text = isMonitoring ? "停止監控" : "啟動監控";
            });
        }

        #endregion

        #region 封包處理

        private void ProcessPacketQueue(CancellationToken cancellationToken)
        {
            WriteLog("封包處理執行緒已啟動", SystemLogLevel.Info);

            try
            {
                foreach (var package in _packetQueue.GetConsumingEnumerable(cancellationToken))
                {
                    // 將封包處理委派回 UI 執行緒
                    this.BeginInvoke(new Action(() => ProcessPackage(package)));
                }
            }
            catch (OperationCanceledException)
            {
                WriteLog("封包處理執行緒已取消", SystemLogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteLog($"封包處理執行緒異常: {ex.Message}", SystemLogLevel.Error);
            }
        }

        private void ProcessPackage(PackageBase package)
        {
            try
            {
                switch (package.DT)
                {
                    case DT.QUOTE_STOCK_MATCH1:
                        ProcessMatchData(package as PI31001);
                        break;

                    case DT.QUOTE_STOCK_DEPTH1:
                        ProcessDepthData(package as PI31002);
                        break;

                    default:
                        // 其他封包類型
                        break;
                }

                _ticksReceivedCount++;
                _lastTickReceived = DateTime.Now;
            }
            catch (Exception ex)
            {
                WriteLog($"處理封包時發生錯誤: {ex.Message}", SystemLogLevel.Error);
            }
        }

        // [修正] 正確處理 PI31001 逐筆成交資料
        private void ProcessMatchData(PI31001 matchData)
        {
            if (matchData == null)
                return;

            string symbol = matchData.StockNo?.Trim();
            if (string.IsNullOrEmpty(symbol))
                return;

            if (!_stockDataCache.TryGetValue(symbol, out var stock))
                return;

            // 解析成交價格和數量
            decimal.TryParse(matchData.MatchPrice, out decimal matchPrice);
            long.TryParse(matchData.TotalMatchQty, out long totalVolume);

            // 更新股票資料
            if (matchPrice > 0)
            {
                stock.Price = matchPrice;

                // 更新 OHLC
                if (stock.OpenPrice == 0)
                {
                    stock.OpenPrice = matchPrice;
                    stock.HighPrice = matchPrice;
                    stock.LowPrice = matchPrice;
                }
                else
                {
                    if (matchPrice > stock.HighPrice)
                        stock.HighPrice = matchPrice;
                    if (matchPrice < stock.LowPrice || stock.LowPrice == 0)
                        stock.LowPrice = matchPrice;
                }

                stock.IsDirty = true;
            }

            stock.Volume = totalVolume;
            stock.LastUpdateTime = DateTime.Now;

            // 通知策略
            if (_strategyInstances.TryGetValue(symbol, out var strategy))
            {
                strategy.OnTick(stock, matchData);
            }
        }

        // [修正] 正確處理 PI31002 五檔報價資料
        private void ProcessDepthData(PI31002 depthData)
        {
            if (depthData == null)
                return;

            string symbol = depthData.StockNo?.Trim();
            if (string.IsNullOrEmpty(symbol))
                return;

            if (!_stockDataCache.TryGetValue(symbol, out var stock))
                return;

            // 解析昨收價
            if (decimal.TryParse(depthData.RefPrice, out decimal refPrice) && refPrice > 0)
            {
                stock.ReferencePrice = refPrice;
            }

            // 解析買一價量
            if (decimal.TryParse(depthData.BestBidPrice1, out decimal bidPrice) && bidPrice > 0)
            {
                stock.BidPrice = bidPrice;
                if (long.TryParse(depthData.BestBidQty1, out long bidQty))
                {
                    stock.BidVolume = bidQty;
                }
            }

            // 解析賣一價量
            if (decimal.TryParse(depthData.BestAskPrice1, out decimal askPrice) && askPrice > 0)
            {
                stock.AskPrice = askPrice;
                if (long.TryParse(depthData.BestAskQty1, out long askQty))
                {
                    stock.AskVolume = askQty;
                }
            }

            // 通知策略
            if (_strategyInstances.TryGetValue(symbol, out var strategy))
            {
                strategy.OnDepthUpdate(stock, depthData);
            }
        }

        #endregion

        #region 策略管理

        private void btnStrategySettings_Click(object sender, EventArgs e)
        {
            if (dgvStrategyStatus.SelectedRows.Count == 0)
            {
                MessageBox.Show("請先選擇一檔股票", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvStrategyStatus.SelectedRows[0];
            var strategyStatus = selectedRow.DataBoundItem as StrategyStatus;

            if (strategyStatus == null)
                return;

            // 取得當前配置
            var currentConfig = _enhancedConfigs.ContainsKey(strategyStatus.Symbol)
                ? _enhancedConfigs[strategyStatus.Symbol]
                : CreateDefaultStrategyConfig();

            // 開啟設定視窗
            using (var settingsForm = new EnhancedStockSettingsForm(
                strategyStatus.Symbol,
                _stockDataCache[strategyStatus.Symbol].Name,
                currentConfig))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    // 更新配置
                    _enhancedConfigs[strategyStatus.Symbol] = settingsForm.Config;

                    // 更新顯示
                    strategyStatus.CapitalAllocation = settingsForm.Config.CapitalAllocation;
                    strategyStatus.ShortSaleType = settingsForm.Config.ShortSaleType;
                    strategyStatus.EntryTimeInForce = settingsForm.Config.EntryTimeInForce;

                    WriteLog($"已更新 {strategyStatus.Symbol} 的策略配置", SystemLogLevel.Info);

                    // 如果策略已啟動，重新初始化
                    if (strategyStatus.IsActive && _strategyInstances.ContainsKey(strategyStatus.Symbol))
                    {
                        var stock = _stockDataCache[strategyStatus.Symbol];
                        _strategyInstances[strategyStatus.Symbol].Initialize(stock.OpenPrice, stock.ReferencePrice);
                    }
                }
            }
        }

        private void btnActivateStrategy_Click(object sender, EventArgs e)
        {
            if (dgvStrategyStatus.SelectedRows.Count == 0)
            {
                MessageBox.Show("請先選擇一檔股票", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!_isTradeServiceConnected)
            {
                MessageBox.Show("請先連接交易服務", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvStrategyStatus.SelectedRows[0];
            var strategyStatus = selectedRow.DataBoundItem as StrategyStatus;

            if (strategyStatus == null)
                return;

            string symbol = strategyStatus.Symbol;

            if (strategyStatus.IsActive)
            {
                // 停用策略
                if (_strategyInstances.ContainsKey(symbol))
                {
                    _strategyInstances[symbol].ResetDailyState();
                    _strategyInstances.Remove(symbol);
                }

                strategyStatus.IsActive = false;
                strategyStatus.Status = "已停用";
                WriteLog($"{symbol} 策略已停用", SystemLogLevel.Info);
            }
            else
            {
                // 啟用策略
                if (!_enhancedConfigs.ContainsKey(symbol))
                {
                    _enhancedConfigs[symbol] = CreateDefaultStrategyConfig();
                }

                var config = _enhancedConfigs[symbol];
                var stock = _stockDataCache[symbol];

                var strategy = new EnhancedOpenShortStrategy(config, _tradingService);
                strategy.OnSignalGenerated += Strategy_OnSignalGenerated;
                strategy.Initialize(stock.OpenPrice, stock.ReferencePrice);

                _strategyInstances[symbol] = strategy;
                strategyStatus.IsActive = true;
                strategyStatus.Status = "運行中";

                WriteLog($"{symbol} 策略已啟用", SystemLogLevel.Info);
            }

            UpdateStrategyStatusDisplay();
        }

        private void Strategy_OnSignalGenerated(object sender, TradeSignal signal)
        {
            SafeUIUpdate(() =>
            {
                // 記錄訊號
                _signalHistory.Insert(0, new TradeSignalRecord
                {
                    Time = signal.Time,
                    Symbol = signal.Symbol,
                    Action = signal.Action,
                    Reason = signal.Reason,
                    Price = signal.Price
                });

                if (_signalHistory.Count > 100)
                {
                    _signalHistory.RemoveAt(_signalHistory.Count - 1);
                }

                // 更新策略狀態
                var status = _strategyStatusList.FirstOrDefault(s => s.Symbol == signal.Symbol);
                if (status != null)
                {
                    status.LastSignal = signal.Reason;
                    status.SignalCount++;
                }

                // 處理訊號
                if (signal.Action == TradeAction.Info)
                {
                    WriteLog($"[{signal.Symbol}] {signal.Reason}", SystemLogLevel.Info);
                }
                else
                {
                    HandleTradeSignal(signal);
                }
            });
        }

        private void HandleTradeSignal(TradeSignal signal)
        {
            if (signal.Action == TradeAction.None || signal.Action == TradeAction.Info)
                return;

            if (!_enhancedConfigs.TryGetValue(signal.Symbol, out var config))
            {
                WriteLog($"找不到 {signal.Symbol} 的策略配置", SystemLogLevel.Error);
                return;
            }

            // 轉換為下單參數
            OrderType orderType = config.ShortSaleType == ShortSaleType.DayTradeShort
                ? OrderType.DayTradeShort
                : OrderType.SelfShort;

            PriceFlag priceFlag = signal.Price > 0
                ? PriceFlag.Limit
                : PriceFlag.Market;

            var timeInForce = config.EntryTimeInForce;

            // 執行下單
            long requestId = _tradingService.PlaceOrder(
                signal,
                orderType,
                priceFlag,
                timeInForce,
                config,
                false);

            if (requestId > 0)
            {
                WriteLog($"[下單] {signal.Symbol} {signal.Action} {signal.Volume}股 @ {signal.Price:F2}, RequestId={requestId}",
                    SystemLogLevel.Info);

                // 通知策略的 BatchOrderManager 記錄掛單
                if (_strategyInstances.TryGetValue(signal.Symbol, out var strategy))
                {
                    var batchManager = strategy.GetBatchOrderManager();
                    batchManager?.AddPendingOrder(requestId, "", signal.Price, signal.Volume);
                }
            }
            else
            {
                WriteLog($"[下單失敗] {signal.Symbol} {signal.Action}", SystemLogLevel.Error);
            }
        }

        private void UpdateStrategyStatusDisplay()
        {
            SafeUIUpdate(() =>
            {
                int activeCount = _strategyStatusList.Count(s => s.IsActive);
                int totalCount = _strategyStatusList.Count;

                if (activeCount == 0)
                {
                    lblStrategyStatus.Text = "策略: 未啟動";
                    lblStrategyStatus.ForeColor = Color.Gray;
                }
                else if (activeCount == totalCount)
                {
                    lblStrategyStatus.Text = $"策略: 全部運行 ({activeCount}/{totalCount})";
                    lblStrategyStatus.ForeColor = Color.Green;
                }
                else
                {
                    lblStrategyStatus.Text = $"策略: 部分運行 ({activeCount}/{totalCount})";
                    lblStrategyStatus.ForeColor = Color.Orange;
                }
            });
        }

        #endregion

        #region 部位管理

        private void UpdatePositionSummary()
        {
            SafeUIUpdate(() =>
            {
                lblTotalPosition.Text = $"總部位: {_positionManager.TotalPositions} 檔";
                lblTotalPnL.Text = $"總損益: {_positionManager.TotalRealizedPnL:N0}";
                lblTotalPnL.ForeColor = _positionManager.TotalRealizedPnL >= 0 ? Color.Green : Color.Red;
            });
        }

        #endregion

        #region 狀態保存與恢復

        private void SaveSessionState()
        {
            try
            {
                var state = new SessionState
                {
                    SaveTimestamp = DateTime.Now,
                    StrategyStatuses = _strategyStatusList.ToList(),
                    Positions = _positionManager.Positions,
                    TradeRecords = _positionManager.TradeRecords,
                    TotalRealizedPnL = _positionManager.TotalRealizedPnL,
                    WatchList = _watchList
                };

                string json = JsonSerializer.Serialize(state, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                File.WriteAllText(SessionStateFilePath, json);
                WriteLog($"交易狀態已保存: {SessionStateFilePath}", SystemLogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteLog($"保存交易狀態失敗: {ex.Message}", SystemLogLevel.Error);
            }
        }

        private bool CheckAndLoadSessionState()
        {
            try
            {
                if (!File.Exists(SessionStateFilePath))
                    return false;

                string json = File.ReadAllText(SessionStateFilePath);
                var state = JsonSerializer.Deserialize<SessionState>(json);

                if (state == null)
                    return false;

                // 恢復選股清單
                if (state.WatchList != null && state.WatchList.Count > 0)
                {
                    _watchList = state.WatchList;

                    foreach (var symbol in _watchList)
                    {
                        var stock = new MonitoredStock { Symbol = symbol };
                        _monitoredStocks.Add(stock);
                        _stockDataCache[symbol] = stock;
                    }
                }

                // 恢復策略狀態
                if (state.StrategyStatuses != null)
                {
                    foreach (var status in state.StrategyStatuses)
                    {
                        _strategyStatusList.Add(status);
                    }
                }

                // 恢復部位
                if (state.Positions != null && state.TradeRecords != null)
                {
                    _positionManager.RestoreState(state.Positions.ToList(),
                        state.TradeRecords.ToList(),
                        state.TotalRealizedPnL);
                }

                return true;
            }
            catch (Exception ex)
            {
                WriteLog($"載入交易狀態失敗: {ex.Message}", SystemLogLevel.Error);
                return false;
            }
        }

        #endregion

        #region K線刷新

        private void SetupCandlestickRefreshTimer()
        {
            _candlestickRefreshTimer = new System.Windows.Forms.Timer();
            _candlestickRefreshTimer.Interval = 200;
            _candlestickRefreshTimer.Tick += (s, e) =>
            {
                if (_isMonitoringStarted)
                {
                    RefreshDirtyCandlesticks();
                }
            };
            _candlestickRefreshTimer.Start();
        }

        private void RefreshDirtyCandlesticks()
        {
            if (dgvMarketData.InvokeRequired)
            {
                dgvMarketData.BeginInvoke(new Action(RefreshDirtyCandlesticks));
                return;
            }

            try
            {
                var candleCol = dgvMarketData.Columns["Candlestick"];
                if (candleCol == null) return;

                foreach (DataGridViewRow row in dgvMarketData.Rows)
                {
                    if (row.DataBoundItem is MonitoredStock stock && stock.IsDirty)
                    {
                        stock.IsDirty = false;
                        dgvMarketData.InvalidateCell(candleCol.Index, row.Index);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"重繪K棒失敗: {ex.Message}");
            }
        }

        #endregion

        #region 輔助方法

        private void WriteLog(string message, SystemLogLevel level = SystemLogLevel.Info)
        {
            var log = new SystemLog
            {
                Time = DateTime.Now,
                Level = level,
                Message = message,
                Source = "System"
            };

            SafeUIUpdate(() =>
            {
                _systemLogs.Insert(0, log);

                if (_systemLogs.Count > 1000)
                {
                    _systemLogs.RemoveAt(_systemLogs.Count - 1);
                }

                Console.WriteLine($"[{log.Time:HH:mm:ss.fff}] [{log.Level}] {log.Message}");
            });
        }

        private void SafeUIUpdate(Action action)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(action);
            }
            else
            {
                action();
            }
        }

        #endregion

        #region 窗體關閉

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (_isMonitoringStarted)
                {
                    StopMonitoringAsync().GetAwaiter().GetResult();
                }

                SaveSessionState();

                if (_isTradeServiceConnected)
                {
                    _tradingService?.Logout();
                }

                quoteCom?.Logout();
                quoteCom?.Dispose();
                _tradingService?.Dispose();

                WriteLog("系統正常關閉", SystemLogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteLog($"關閉系統時發生錯誤: {ex.Message}", SystemLogLevel.Error);
            }

            base.OnFormClosing(e);
        }

        #endregion
    }

    #region 資料模型

    public class SessionState
    {
        public DateTime SaveTimestamp { get; set; }
        public List<StrategyStatus> StrategyStatuses { get; set; }
        public BindingList<Position> Positions { get; set; }
        public BindingList<TradeRecord> TradeRecords { get; set; }
        public decimal TotalRealizedPnL { get; set; }
        public List<string> WatchList { get; set; }
    }

    public enum SystemLogLevel
    {
        Debug, Info, Warning, Error
    }

    public class StrategyStatus
    {
        public string Symbol { get; set; }
        public string StrategyName { get; set; }
        public string Status { get; set; } = "等待中";
        public string LastSignal { get; set; } = "無";
        public int SignalCount { get; set; } = 0;
        public decimal CapitalAllocation { get; set; } = 1000000m;
        public ShortSaleType ShortSaleType { get; set; } = ShortSaleType.DayTradeShort;
        public TimeInForce EntryTimeInForce { get; set; } = TimeInForce.ROD;
        public bool IsActive { get; set; } = false;
        public string CapitalAllocationDisplay => CapitalAllocation.ToString("N0");
        public string ShortSaleTypeDisplay => ShortSaleType == ShortSaleType.DayTradeShort ? "現股當沖" : "融券";
    }

    public class TradeSignalRecord
    {
        public DateTime Time { get; set; }
        public string Symbol { get; set; }
        public TradeAction Action { get; set; }
        public string Reason { get; set; }
        public decimal Price { get; set; }
    }

    public class SystemLog
    {
        public DateTime Time { get; set; }
        public SystemLogLevel Level { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
    }

    public class MonitoredStock
    {
        public string Symbol { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal ReferencePrice { get; set; }
        public long Volume { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public string LastUpdateTimeText => LastUpdateTime.ToString("HH:mm:ss.fff");
        public decimal Change => (Price > 0 && ReferencePrice > 0) ? (Price - ReferencePrice) : 0;
        public decimal ChangePercent => (ReferencePrice > 0) ? (Change / ReferencePrice * 100) : 0;
        public decimal BidPrice { get; set; }
        public long BidVolume { get; set; }
        public decimal AskPrice { get; set; }
        public long AskVolume { get; set; }
        public decimal OpenPrice { get; set; }
        public decimal HighPrice { get; set; }
        public decimal LowPrice { get; set; }
        public bool IsRedCandle => Price >= OpenPrice;

        [System.Text.Json.Serialization.JsonIgnore]
        public bool IsDirty { get; set; } = false;
    }

    #endregion
}