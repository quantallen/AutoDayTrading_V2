// Form1.Designer_Fixed.cs - 完整修正版
namespace DayTradingSystem
{
    partial class AutoTradingMainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // 控件宣告
            this.panelTop = new System.Windows.Forms.Panel();
            this.tabControlMain = new System.Windows.Forms.TabControl();

            // 分頁
            this.tabPageMarketData = new System.Windows.Forms.TabPage();
            this.tabPageStrategy = new System.Windows.Forms.TabPage();
            this.tabPagePositions = new System.Windows.Forms.TabPage();
            this.tabPageSignals = new System.Windows.Forms.TabPage();
            this.tabPageLogs = new System.Windows.Forms.TabPage();

            // 行情連線群組
            this.groupBoxQuote = new System.Windows.Forms.GroupBox();
            this.txtKGIID = new System.Windows.Forms.TextBox();
            this.txtKGIPwd = new System.Windows.Forms.TextBox();
            this.lblKGIID = new System.Windows.Forms.Label();
            this.lblKGIPwd = new System.Windows.Forms.Label();
            this.btnConnectKGI = new System.Windows.Forms.Button();
            this.lblKgiStatus = new System.Windows.Forms.Label();

            // 交易連線群組
            this.groupBoxTrade = new System.Windows.Forms.GroupBox();
            this.txtTradeIP = new System.Windows.Forms.TextBox();
            this.txtTradePort = new System.Windows.Forms.TextBox();
            this.txtTradeBrokerID = new System.Windows.Forms.TextBox();
            this.txtTradeAccount = new System.Windows.Forms.TextBox();
            this.txtTradeID = new System.Windows.Forms.TextBox();
            this.txtTradePwd = new System.Windows.Forms.TextBox();
            this.lblTradeIP = new System.Windows.Forms.Label();
            this.lblTradePort = new System.Windows.Forms.Label();
            this.lblTradeBrokerID = new System.Windows.Forms.Label();
            this.lblTradeAccount = new System.Windows.Forms.Label();
            this.lblTradeID = new System.Windows.Forms.Label();
            this.lblTradePwd = new System.Windows.Forms.Label();
            this.btnConnectTrade = new System.Windows.Forms.Button();
            this.lblTradeStatus = new System.Windows.Forms.Label();

            // 系統控制群組
            this.groupBoxControl = new System.Windows.Forms.GroupBox();
            this.btnLoadWatchList = new System.Windows.Forms.Button();
            this.btnStartMonitoring = new System.Windows.Forms.Button();
            this.btnEmergencyStop = new System.Windows.Forms.Button();

            // 系統狀態群組
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.lblGatewayAddress = new System.Windows.Forms.Label();
            this.lblMonitoringStatus = new System.Windows.Forms.Label();
            this.lblStrategyStatus = new System.Windows.Forms.Label();
            this.lblServerTime = new System.Windows.Forms.Label();

            // 市場數據 DataGridView
            this.dgvMarketData = new System.Windows.Forms.DataGridView();

            // 策略狀態 DataGridView 和按鈕
            this.dgvStrategyStatus = new System.Windows.Forms.DataGridView();
            this.btnStrategySettings = new System.Windows.Forms.Button();
            this.btnActivateStrategy = new System.Windows.Forms.Button();

            // 部位管理
            this.dgvPositions = new System.Windows.Forms.DataGridView();
            this.dgvTradeRecords = new System.Windows.Forms.DataGridView();
            this.lblTotalPosition = new System.Windows.Forms.Label();
            this.lblTotalPnL = new System.Windows.Forms.Label();

            // 訊號歷史
            this.dgvSignalHistory = new System.Windows.Forms.DataGridView();

            // 系統日誌
            this.dgvSystemLog = new System.Windows.Forms.DataGridView();

            // 開始佈局
            this.panelTop.SuspendLayout();
            this.groupBoxQuote.SuspendLayout();
            this.groupBoxTrade.SuspendLayout();
            this.groupBoxControl.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabPageMarketData.SuspendLayout();
            this.tabPageStrategy.SuspendLayout();
            this.tabPagePositions.SuspendLayout();
            this.tabPageSignals.SuspendLayout();
            this.tabPageLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarketData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStrategyStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTradeRecords)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSignalHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemLog)).BeginInit();
            this.SuspendLayout();

            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelTop.Controls.Add(this.groupBoxQuote);
            this.panelTop.Controls.Add(this.groupBoxTrade);
            this.panelTop.Controls.Add(this.groupBoxControl);
            this.panelTop.Controls.Add(this.groupBoxStatus);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1600, 140);
            this.panelTop.TabIndex = 0;

            // 
            // groupBoxQuote
            // 
            this.groupBoxQuote.Controls.Add(this.lblKGIID);
            this.groupBoxQuote.Controls.Add(this.txtKGIID);
            this.groupBoxQuote.Controls.Add(this.lblKGIPwd);
            this.groupBoxQuote.Controls.Add(this.txtKGIPwd);
            this.groupBoxQuote.Controls.Add(this.btnConnectKGI);
            this.groupBoxQuote.Controls.Add(this.lblKgiStatus);
            this.groupBoxQuote.ForeColor = System.Drawing.Color.White;
            this.groupBoxQuote.Location = new System.Drawing.Point(12, 12);
            this.groupBoxQuote.Name = "groupBoxQuote";
            this.groupBoxQuote.Size = new System.Drawing.Size(220, 115);
            this.groupBoxQuote.TabIndex = 0;
            this.groupBoxQuote.TabStop = false;
            this.groupBoxQuote.Text = "行情連線 (QuoteCom)";

            // 
            // lblKGIID
            // 
            this.lblKGIID.AutoSize = true;
            this.lblKGIID.Location = new System.Drawing.Point(10, 25);
            this.lblKGIID.Name = "lblKGIID";
            this.lblKGIID.Size = new System.Drawing.Size(60, 12);
            this.lblKGIID.TabIndex = 0;
            this.lblKGIID.Text = "Source ID:";

            // 
            // txtKGIID
            // 
            this.txtKGIID.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtKGIID.ForeColor = System.Drawing.Color.White;
            this.txtKGIID.Location = new System.Drawing.Point(75, 22);
            this.txtKGIID.Name = "txtKGIID";
            this.txtKGIID.Size = new System.Drawing.Size(130, 22);
            this.txtKGIID.TabIndex = 1;

            // 
            // lblKGIPwd
            // 
            this.lblKGIPwd.AutoSize = true;
            this.lblKGIPwd.Location = new System.Drawing.Point(10, 50);
            this.lblKGIPwd.Name = "lblKGIPwd";
            this.lblKGIPwd.Size = new System.Drawing.Size(40, 12);
            this.lblKGIPwd.TabIndex = 2;
            this.lblKGIPwd.Text = "Token:";

            // 
            // txtKGIPwd
            // 
            this.txtKGIPwd.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtKGIPwd.ForeColor = System.Drawing.Color.White;
            this.txtKGIPwd.Location = new System.Drawing.Point(75, 47);
            this.txtKGIPwd.Name = "txtKGIPwd";
            this.txtKGIPwd.PasswordChar = '*';
            this.txtKGIPwd.Size = new System.Drawing.Size(130, 22);
            this.txtKGIPwd.TabIndex = 3;

            // 
            // btnConnectKGI
            // 
            this.btnConnectKGI.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnConnectKGI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnectKGI.ForeColor = System.Drawing.Color.White;
            this.btnConnectKGI.Location = new System.Drawing.Point(10, 75);
            this.btnConnectKGI.Name = "btnConnectKGI";
            this.btnConnectKGI.Size = new System.Drawing.Size(80, 28);
            this.btnConnectKGI.TabIndex = 4;
            this.btnConnectKGI.Text = "連接行情";
            this.btnConnectKGI.UseVisualStyleBackColor = false;
            this.btnConnectKGI.Click += new System.EventHandler(this.btnConnectKGI_Click);

            // 
            // lblKgiStatus
            // 
            this.lblKgiStatus.AutoSize = true;
            this.lblKgiStatus.ForeColor = System.Drawing.Color.Red;
            this.lblKgiStatus.Location = new System.Drawing.Point(95, 82);
            this.lblKgiStatus.Name = "lblKgiStatus";
            this.lblKgiStatus.Size = new System.Drawing.Size(65, 12);
            this.lblKgiStatus.TabIndex = 5;
            this.lblKgiStatus.Text = "行情: 未連線";

            // 
            // groupBoxTrade
            // 
            this.groupBoxTrade.Controls.Add(this.lblTradeIP);
            this.groupBoxTrade.Controls.Add(this.txtTradeIP);
            this.groupBoxTrade.Controls.Add(this.lblTradePort);
            this.groupBoxTrade.Controls.Add(this.txtTradePort);
            this.groupBoxTrade.Controls.Add(this.lblTradeBrokerID);
            this.groupBoxTrade.Controls.Add(this.txtTradeBrokerID);
            this.groupBoxTrade.Controls.Add(this.lblTradeAccount);
            this.groupBoxTrade.Controls.Add(this.txtTradeAccount);
            this.groupBoxTrade.Controls.Add(this.lblTradeID);
            this.groupBoxTrade.Controls.Add(this.txtTradeID);
            this.groupBoxTrade.Controls.Add(this.lblTradePwd);
            this.groupBoxTrade.Controls.Add(this.txtTradePwd);
            this.groupBoxTrade.Controls.Add(this.btnConnectTrade);
            this.groupBoxTrade.Controls.Add(this.lblTradeStatus);
            this.groupBoxTrade.ForeColor = System.Drawing.Color.White;
            this.groupBoxTrade.Location = new System.Drawing.Point(240, 12);
            this.groupBoxTrade.Name = "groupBoxTrade";
            this.groupBoxTrade.Size = new System.Drawing.Size(480, 115);
            this.groupBoxTrade.TabIndex = 1;
            this.groupBoxTrade.TabStop = false;
            this.groupBoxTrade.Text = "交易連線 (TaiFexCom)";

            // IP
            this.lblTradeIP.AutoSize = true;
            this.lblTradeIP.Location = new System.Drawing.Point(10, 25);
            this.lblTradeIP.Name = "lblTradeIP";
            this.lblTradeIP.Size = new System.Drawing.Size(20, 12);
            this.lblTradeIP.TabIndex = 0;
            this.lblTradeIP.Text = "IP:";

            this.txtTradeIP.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtTradeIP.ForeColor = System.Drawing.Color.White;
            this.txtTradeIP.Location = new System.Drawing.Point(35, 22);
            this.txtTradeIP.Name = "txtTradeIP";
            this.txtTradeIP.Size = new System.Drawing.Size(100, 22);
            this.txtTradeIP.TabIndex = 1;

            // Port
            this.lblTradePort.AutoSize = true;
            this.lblTradePort.Location = new System.Drawing.Point(140, 25);
            this.lblTradePort.Name = "lblTradePort";
            this.lblTradePort.Size = new System.Drawing.Size(30, 12);
            this.lblTradePort.TabIndex = 2;
            this.lblTradePort.Text = "Port:";

            this.txtTradePort.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtTradePort.ForeColor = System.Drawing.Color.White;
            this.txtTradePort.Location = new System.Drawing.Point(175, 22);
            this.txtTradePort.Name = "txtTradePort";
            this.txtTradePort.Size = new System.Drawing.Size(60, 22);
            this.txtTradePort.TabIndex = 3;

            // 券商代碼
            this.lblTradeBrokerID.AutoSize = true;
            this.lblTradeBrokerID.Location = new System.Drawing.Point(240, 25);
            this.lblTradeBrokerID.Name = "lblTradeBrokerID";
            this.lblTradeBrokerID.Size = new System.Drawing.Size(65, 12);
            this.lblTradeBrokerID.TabIndex = 4;
            this.lblTradeBrokerID.Text = "券商代碼:";

            this.txtTradeBrokerID.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtTradeBrokerID.ForeColor = System.Drawing.Color.White;
            this.txtTradeBrokerID.Location = new System.Drawing.Point(310, 22);
            this.txtTradeBrokerID.Name = "txtTradeBrokerID";
            this.txtTradeBrokerID.Size = new System.Drawing.Size(60, 22);
            this.txtTradeBrokerID.TabIndex = 5;

            // 帳號
            this.lblTradeAccount.AutoSize = true;
            this.lblTradeAccount.Location = new System.Drawing.Point(10, 52);
            this.lblTradeAccount.Name = "lblTradeAccount";
            this.lblTradeAccount.Size = new System.Drawing.Size(40, 12);
            this.lblTradeAccount.TabIndex = 6;
            this.lblTradeAccount.Text = "帳號:";

            this.txtTradeAccount.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtTradeAccount.ForeColor = System.Drawing.Color.White;
            this.txtTradeAccount.Location = new System.Drawing.Point(55, 49);
            this.txtTradeAccount.Name = "txtTradeAccount";
            this.txtTradeAccount.Size = new System.Drawing.Size(100, 22);
            this.txtTradeAccount.TabIndex = 7;

            // 用戶ID
            this.lblTradeID.AutoSize = true;
            this.lblTradeID.Location = new System.Drawing.Point(165, 52);
            this.lblTradeID.Name = "lblTradeID";
            this.lblTradeID.Size = new System.Drawing.Size(50, 12);
            this.lblTradeID.TabIndex = 8;
            this.lblTradeID.Text = "用戶ID:";

            this.txtTradeID.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtTradeID.ForeColor = System.Drawing.Color.White;
            this.txtTradeID.Location = new System.Drawing.Point(220, 49);
            this.txtTradeID.Name = "txtTradeID";
            this.txtTradeID.Size = new System.Drawing.Size(80, 22);
            this.txtTradeID.TabIndex = 9;

            // 密碼
            this.lblTradePwd.AutoSize = true;
            this.lblTradePwd.Location = new System.Drawing.Point(310, 52);
            this.lblTradePwd.Name = "lblTradePwd";
            this.lblTradePwd.Size = new System.Drawing.Size(40, 12);
            this.lblTradePwd.TabIndex = 10;
            this.lblTradePwd.Text = "密碼:";

            this.txtTradePwd.BackColor = System.Drawing.Color.FromArgb(62, 62, 66);
            this.txtTradePwd.ForeColor = System.Drawing.Color.White;
            this.txtTradePwd.Location = new System.Drawing.Point(355, 49);
            this.txtTradePwd.Name = "txtTradePwd";
            this.txtTradePwd.PasswordChar = '*';
            this.txtTradePwd.Size = new System.Drawing.Size(80, 22);
            this.txtTradePwd.TabIndex = 11;

            // 連接按鈕
            this.btnConnectTrade.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnConnectTrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnectTrade.ForeColor = System.Drawing.Color.White;
            this.btnConnectTrade.Location = new System.Drawing.Point(10, 79);
            this.btnConnectTrade.Name = "btnConnectTrade";
            this.btnConnectTrade.Size = new System.Drawing.Size(80, 28);
            this.btnConnectTrade.TabIndex = 12;
            this.btnConnectTrade.Text = "連接交易";
            this.btnConnectTrade.UseVisualStyleBackColor = false;
            this.btnConnectTrade.Click += new System.EventHandler(this.btnConnectTrade_Click);

            // 狀態標籤
            this.lblTradeStatus.AutoSize = true;
            this.lblTradeStatus.ForeColor = System.Drawing.Color.Red;
            this.lblTradeStatus.Location = new System.Drawing.Point(100, 86);
            this.lblTradeStatus.Name = "lblTradeStatus";
            this.lblTradeStatus.Size = new System.Drawing.Size(65, 12);
            this.lblTradeStatus.TabIndex = 13;
            this.lblTradeStatus.Text = "交易: 未連線";

            // 
            // groupBoxControl
            // 
            this.groupBoxControl.Controls.Add(this.btnLoadWatchList);
            this.groupBoxControl.Controls.Add(this.btnStartMonitoring);
            this.groupBoxControl.Controls.Add(this.btnEmergencyStop);
            this.groupBoxControl.ForeColor = System.Drawing.Color.White;
            this.groupBoxControl.Location = new System.Drawing.Point(730, 12);
            this.groupBoxControl.Name = "groupBoxControl";
            this.groupBoxControl.Size = new System.Drawing.Size(280, 115);
            this.groupBoxControl.TabIndex = 2;
            this.groupBoxControl.TabStop = false;
            this.groupBoxControl.Text = "系統控制";

            // 
            // btnLoadWatchList
            // 
            this.btnLoadWatchList.BackColor = System.Drawing.Color.FromArgb(16, 110, 190);
            this.btnLoadWatchList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadWatchList.ForeColor = System.Drawing.Color.White;
            this.btnLoadWatchList.Location = new System.Drawing.Point(10, 25);
            this.btnLoadWatchList.Name = "btnLoadWatchList";
            this.btnLoadWatchList.Size = new System.Drawing.Size(120, 35);
            this.btnLoadWatchList.TabIndex = 0;
            this.btnLoadWatchList.Text = "載入選股清單";
            this.btnLoadWatchList.UseVisualStyleBackColor = false;
            this.btnLoadWatchList.Click += new System.EventHandler(this.btnLoadWatchList_Click);

            // 
            // btnStartMonitoring
            // 
            this.btnStartMonitoring.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnStartMonitoring.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartMonitoring.ForeColor = System.Drawing.Color.White;
            this.btnStartMonitoring.Location = new System.Drawing.Point(145, 25);
            this.btnStartMonitoring.Name = "btnStartMonitoring";
            this.btnStartMonitoring.Size = new System.Drawing.Size(120, 35);
            this.btnStartMonitoring.TabIndex = 1;
            this.btnStartMonitoring.Text = "啟動監控";
            this.btnStartMonitoring.UseVisualStyleBackColor = false;
            this.btnStartMonitoring.Click += new System.EventHandler(this.btnStartMonitoring_Click);

            // 
            // btnEmergencyStop
            // 
            this.btnEmergencyStop.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnEmergencyStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmergencyStop.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Bold);
            this.btnEmergencyStop.ForeColor = System.Drawing.Color.White;
            this.btnEmergencyStop.Location = new System.Drawing.Point(10, 70);
            this.btnEmergencyStop.Name = "btnEmergencyStop";
            this.btnEmergencyStop.Size = new System.Drawing.Size(255, 35);
            this.btnEmergencyStop.TabIndex = 2;
            this.btnEmergencyStop.Text = "🛑 緊急停止";
            this.btnEmergencyStop.UseVisualStyleBackColor = false;

            // 
            // groupBoxStatus
            // 
            this.groupBoxStatus.Controls.Add(this.lblGatewayAddress);
            this.groupBoxStatus.Controls.Add(this.lblMonitoringStatus);
            this.groupBoxStatus.Controls.Add(this.lblStrategyStatus);
            this.groupBoxStatus.Controls.Add(this.lblServerTime);
            this.groupBoxStatus.ForeColor = System.Drawing.Color.White;
            this.groupBoxStatus.Location = new System.Drawing.Point(1020, 12);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Size = new System.Drawing.Size(300, 115);
            this.groupBoxStatus.TabIndex = 3;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Text = "系統狀態";

            // 
            // lblGatewayAddress
            // 
            this.lblGatewayAddress.AutoSize = true;
            this.lblGatewayAddress.Location = new System.Drawing.Point(10, 25);
            this.lblGatewayAddress.Name = "lblGatewayAddress";
            this.lblGatewayAddress.Size = new System.Drawing.Size(150, 12);
            this.lblGatewayAddress.TabIndex = 0;
            this.lblGatewayAddress.Text = "Gateway: quoteapi.kgi.com.tw";

            // 
            // lblMonitoringStatus
            // 
            this.lblMonitoringStatus.AutoSize = true;
            this.lblMonitoringStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblMonitoringStatus.Location = new System.Drawing.Point(10, 45);
            this.lblMonitoringStatus.Name = "lblMonitoringStatus";
            this.lblMonitoringStatus.Size = new System.Drawing.Size(65, 12);
            this.lblMonitoringStatus.TabIndex = 1;
            this.lblMonitoringStatus.Text = "監控: 未啟動";

            // 
            // lblStrategyStatus
            // 
            this.lblStrategyStatus.AutoSize = true;
            this.lblStrategyStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStrategyStatus.Location = new System.Drawing.Point(10, 65);
            this.lblStrategyStatus.Name = "lblStrategyStatus";
            this.lblStrategyStatus.Size = new System.Drawing.Size(77, 12);
            this.lblStrategyStatus.TabIndex = 2;
            this.lblStrategyStatus.Text = "策略: 未初始化";

            // 
            // lblServerTime
            // 
            this.lblServerTime.AutoSize = true;
            this.lblServerTime.Location = new System.Drawing.Point(10, 85);
            this.lblServerTime.Name = "lblServerTime";
            this.lblServerTime.Size = new System.Drawing.Size(100, 12);
            this.lblServerTime.TabIndex = 3;
            this.lblServerTime.Text = "伺服器時間: --:--:--";

            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageMarketData);
            this.tabControlMain.Controls.Add(this.tabPageStrategy);
            this.tabControlMain.Controls.Add(this.tabPagePositions);
            this.tabControlMain.Controls.Add(this.tabPageSignals);
            this.tabControlMain.Controls.Add(this.tabPageLogs);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 140);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1600, 660);
            this.tabControlMain.TabIndex = 1;

            // 
            // tabPageMarketData
            // 
            this.tabPageMarketData.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.tabPageMarketData.Controls.Add(this.dgvMarketData);
            this.tabPageMarketData.Location = new System.Drawing.Point(4, 22);
            this.tabPageMarketData.Name = "tabPageMarketData";
            this.tabPageMarketData.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMarketData.Size = new System.Drawing.Size(1592, 634);
            this.tabPageMarketData.TabIndex = 0;
            this.tabPageMarketData.Text = "市場數據";

            // 
            // dgvMarketData
            // 
            this.dgvMarketData.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvMarketData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMarketData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMarketData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMarketData.Location = new System.Drawing.Point(3, 3);
            this.dgvMarketData.Name = "dgvMarketData";
            this.dgvMarketData.RowTemplate.Height = 24;
            this.dgvMarketData.Size = new System.Drawing.Size(1586, 628);
            this.dgvMarketData.TabIndex = 0;

            // 
            // tabPageStrategy
            // 
            this.tabPageStrategy.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.tabPageStrategy.Controls.Add(this.dgvStrategyStatus);
            this.tabPageStrategy.Controls.Add(this.btnStrategySettings);
            this.tabPageStrategy.Controls.Add(this.btnActivateStrategy);
            this.tabPageStrategy.Location = new System.Drawing.Point(4, 22);
            this.tabPageStrategy.Name = "tabPageStrategy";
            this.tabPageStrategy.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStrategy.Size = new System.Drawing.Size(1592, 634);
            this.tabPageStrategy.TabIndex = 1;
            this.tabPageStrategy.Text = "策略狀態";

            // 
            // dgvStrategyStatus
            // 
            this.dgvStrategyStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStrategyStatus.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvStrategyStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStrategyStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStrategyStatus.Location = new System.Drawing.Point(3, 3);
            this.dgvStrategyStatus.Name = "dgvStrategyStatus";
            this.dgvStrategyStatus.RowTemplate.Height = 24;
            this.dgvStrategyStatus.Size = new System.Drawing.Size(1586, 580);
            this.dgvStrategyStatus.TabIndex = 0;

            // 
            // btnStrategySettings
            // 
            this.btnStrategySettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStrategySettings.BackColor = System.Drawing.Color.FromArgb(16, 110, 190);
            this.btnStrategySettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStrategySettings.ForeColor = System.Drawing.Color.White;
            this.btnStrategySettings.Location = new System.Drawing.Point(10, 595);
            this.btnStrategySettings.Name = "btnStrategySettings";
            this.btnStrategySettings.Size = new System.Drawing.Size(120, 30);
            this.btnStrategySettings.TabIndex = 1;
            this.btnStrategySettings.Text = "策略設定";
            this.btnStrategySettings.UseVisualStyleBackColor = false;
            this.btnStrategySettings.Click += new System.EventHandler(this.btnStrategySettings_Click);

            // 
            // btnActivateStrategy
            // 
            this.btnActivateStrategy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnActivateStrategy.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnActivateStrategy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivateStrategy.ForeColor = System.Drawing.Color.White;
            this.btnActivateStrategy.Location = new System.Drawing.Point(140, 595);
            this.btnActivateStrategy.Name = "btnActivateStrategy";
            this.btnActivateStrategy.Size = new System.Drawing.Size(120, 30);
            this.btnActivateStrategy.TabIndex = 2;
            this.btnActivateStrategy.Text = "啟用/停用策略";
            this.btnActivateStrategy.UseVisualStyleBackColor = false;
            this.btnActivateStrategy.Click += new System.EventHandler(this.btnActivateStrategy_Click);

            // 
            // tabPagePositions
            // 
            this.tabPagePositions.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.tabPagePositions.Controls.Add(this.dgvPositions);
            this.tabPagePositions.Controls.Add(this.dgvTradeRecords);
            this.tabPagePositions.Controls.Add(this.lblTotalPosition);
            this.tabPagePositions.Controls.Add(this.lblTotalPnL);
            this.tabPagePositions.Location = new System.Drawing.Point(4, 22);
            this.tabPagePositions.Name = "tabPagePositions";
            this.tabPagePositions.Size = new System.Drawing.Size(1592, 634);
            this.tabPagePositions.TabIndex = 2;
            this.tabPagePositions.Text = "部位管理";

            // 
            // dgvPositions
            // 
            this.dgvPositions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPositions.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvPositions.Location = new System.Drawing.Point(3, 40);
            this.dgvPositions.Name = "dgvPositions";
            this.dgvPositions.Size = new System.Drawing.Size(1586, 280);
            this.dgvPositions.TabIndex = 0;

            // 
            // dgvTradeRecords
            // 
            this.dgvTradeRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTradeRecords.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvTradeRecords.Location = new System.Drawing.Point(3, 330);
            this.dgvTradeRecords.Name = "dgvTradeRecords";
            this.dgvTradeRecords.Size = new System.Drawing.Size(1586, 301);
            this.dgvTradeRecords.TabIndex = 1;

            // 
            // lblTotalPosition
            // 
            this.lblTotalPosition.AutoSize = true;
            this.lblTotalPosition.ForeColor = System.Drawing.Color.White;
            this.lblTotalPosition.Font = new System.Drawing.Font("Microsoft JhengHei", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPosition.Location = new System.Drawing.Point(10, 10);
            this.lblTotalPosition.Name = "lblTotalPosition";
            this.lblTotalPosition.Size = new System.Drawing.Size(80, 18);
            this.lblTotalPosition.TabIndex = 2;
            this.lblTotalPosition.Text = "總部位: 0 檔";

            // 
            // lblTotalPnL
            // 
            this.lblTotalPnL.AutoSize = true;
            this.lblTotalPnL.ForeColor = System.Drawing.Color.White;
            this.lblTotalPnL.Font = new System.Drawing.Font("Microsoft JhengHei", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPnL.Location = new System.Drawing.Point(150, 10);
            this.lblTotalPnL.Name = "lblTotalPnL";
            this.lblTotalPnL.Size = new System.Drawing.Size(80, 18);
            this.lblTotalPnL.TabIndex = 3;
            this.lblTotalPnL.Text = "總損益: $0";

            // 
            // tabPageSignals
            // 
            this.tabPageSignals.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.tabPageSignals.Controls.Add(this.dgvSignalHistory);
            this.tabPageSignals.Location = new System.Drawing.Point(4, 22);
            this.tabPageSignals.Name = "tabPageSignals";
            this.tabPageSignals.Size = new System.Drawing.Size(1592, 634);
            this.tabPageSignals.TabIndex = 3;
            this.tabPageSignals.Text = "訊號歷史";

            // 
            // dgvSignalHistory
            // 
            this.dgvSignalHistory.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvSignalHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSignalHistory.Location = new System.Drawing.Point(0, 0);
            this.dgvSignalHistory.Name = "dgvSignalHistory";
            this.dgvSignalHistory.Size = new System.Drawing.Size(1592, 634);
            this.dgvSignalHistory.TabIndex = 0;

            // 
            // tabPageLogs
            // 
            this.tabPageLogs.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.tabPageLogs.Controls.Add(this.dgvSystemLog);
            this.tabPageLogs.Location = new System.Drawing.Point(4, 22);
            this.tabPageLogs.Name = "tabPageLogs";
            this.tabPageLogs.Size = new System.Drawing.Size(1592, 634);
            this.tabPageLogs.TabIndex = 4;
            this.tabPageLogs.Text = "系統日誌";

            // 
            // dgvSystemLog
            // 
            this.dgvSystemLog.BackgroundColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.dgvSystemLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSystemLog.Location = new System.Drawing.Point(0, 0);
            this.dgvSystemLog.Name = "dgvSystemLog";
            this.dgvSystemLog.Size = new System.Drawing.Size(1592, 634);
            this.dgvSystemLog.TabIndex = 0;

            // 
            // AutoTradingMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(1600, 800);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.panelTop);
            this.Name = "AutoTradingMainForm";
            this.Text = "當沖實盤系統 - 增強型開盤做空策略";
            this.Load += new System.EventHandler(this.AutoTradingMainForm_Load);

            // 結束佈局
            this.panelTop.ResumeLayout(false);
            this.groupBoxQuote.ResumeLayout(false);
            this.groupBoxQuote.PerformLayout();
            this.groupBoxTrade.ResumeLayout(false);
            this.groupBoxTrade.PerformLayout();
            this.groupBoxControl.ResumeLayout(false);
            this.groupBoxStatus.ResumeLayout(false);
            this.groupBoxStatus.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabPageMarketData.ResumeLayout(false);
            this.tabPageStrategy.ResumeLayout(false);
            this.tabPagePositions.ResumeLayout(false);
            this.tabPagePositions.PerformLayout();
            this.tabPageSignals.ResumeLayout(false);
            this.tabPageLogs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarketData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStrategyStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTradeRecords)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSignalHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemLog)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // 控件宣告
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TabControl tabControlMain;

        // 分頁
        private System.Windows.Forms.TabPage tabPageMarketData;
        private System.Windows.Forms.TabPage tabPageStrategy;
        private System.Windows.Forms.TabPage tabPagePositions;
        private System.Windows.Forms.TabPage tabPageSignals;
        private System.Windows.Forms.TabPage tabPageLogs;

        // 行情連線群組
        private System.Windows.Forms.GroupBox groupBoxQuote;
        private System.Windows.Forms.TextBox txtKGIID;
        private System.Windows.Forms.TextBox txtKGIPwd;
        private System.Windows.Forms.Label lblKGIID;
        private System.Windows.Forms.Label lblKGIPwd;
        private System.Windows.Forms.Button btnConnectKGI;
        private System.Windows.Forms.Label lblKgiStatus;

        // 交易連線群組
        private System.Windows.Forms.GroupBox groupBoxTrade;
        private System.Windows.Forms.TextBox txtTradeIP;
        private System.Windows.Forms.TextBox txtTradePort;
        private System.Windows.Forms.TextBox txtTradeBrokerID;
        private System.Windows.Forms.TextBox txtTradeAccount;
        private System.Windows.Forms.TextBox txtTradeID;
        private System.Windows.Forms.TextBox txtTradePwd;
        private System.Windows.Forms.Label lblTradeIP;
        private System.Windows.Forms.Label lblTradePort;
        private System.Windows.Forms.Label lblTradeBrokerID;
        private System.Windows.Forms.Label lblTradeAccount;
        private System.Windows.Forms.Label lblTradeID;
        private System.Windows.Forms.Label lblTradePwd;
        private System.Windows.Forms.Button btnConnectTrade;
        private System.Windows.Forms.Label lblTradeStatus;

        // 系統控制群組
        private System.Windows.Forms.GroupBox groupBoxControl;
        private System.Windows.Forms.Button btnLoadWatchList;
        private System.Windows.Forms.Button btnStartMonitoring;
        private System.Windows.Forms.Button btnEmergencyStop;

        // 系統狀態群組
        private System.Windows.Forms.GroupBox groupBoxStatus;
        private System.Windows.Forms.Label lblGatewayAddress;
        private System.Windows.Forms.Label lblMonitoringStatus;
        private System.Windows.Forms.Label lblStrategyStatus;
        private System.Windows.Forms.Label lblServerTime;

        // DataGridView
        private System.Windows.Forms.DataGridView dgvMarketData;
        private System.Windows.Forms.DataGridView dgvStrategyStatus;
        private System.Windows.Forms.DataGridView dgvPositions;
        private System.Windows.Forms.DataGridView dgvTradeRecords;
        private System.Windows.Forms.DataGridView dgvSignalHistory;
        private System.Windows.Forms.DataGridView dgvSystemLog;

        // 策略按鈕
        private System.Windows.Forms.Button btnStrategySettings;
        private System.Windows.Forms.Button btnActivateStrategy;

        // 部位標籤
        private System.Windows.Forms.Label lblTotalPosition;
        private System.Windows.Forms.Label lblTotalPnL;
    }
}