namespace DayTradingSystem
{
    partial class KGITradingTestForm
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
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtTradeAccount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTradeBrokerID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTradePwd = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTradeID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTradePort = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTradeIP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpOrderEntry = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.numCapital = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.txtSymbol = new System.Windows.Forms.TextBox();
            this.numMaxChaseAttempts = new System.Windows.Forms.NumericUpDown();
            this.chkChasePartialFills = new System.Windows.Forms.CheckBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbPriceFlag = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbShortSaleType = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbTimeInForce = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbAction = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.grpLiveOrders = new System.Windows.Forms.GroupBox();
            this.dgvLiveOrders = new System.Windows.Forms.DataGridView();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.grpLogs = new System.Windows.Forms.GroupBox();
            this.txtLogs = new System.Windows.Forms.TextBox();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPagePositions = new System.Windows.Forms.TabPage();
            this.dgvPositions = new System.Windows.Forms.DataGridView();
            this.tabPageTrades = new System.Windows.Forms.TabPage();
            this.dgvTradeRecords = new System.Windows.Forms.DataGridView();
            // [新增] 中台查詢相關控件
            this.grpInventory = new System.Windows.Forms.GroupBox();
            this.btnQueryInventory = new System.Windows.Forms.Button();
            this.chkAutoQueryInventory = new System.Windows.Forms.CheckBox();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblPositionCount = new System.Windows.Forms.Label();
            this.lblSyncStatus = new System.Windows.Forms.Label();
            this.lblUnrealizedPnL = new System.Windows.Forms.Label();
            this.lblRealizedPnL = new System.Windows.Forms.Label();
            this.lblNetPnL = new System.Windows.Forms.Label();

            this.grpConnection.SuspendLayout();
            this.grpOrderEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapital)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxChaseAttempts)).BeginInit();
            this.grpLiveOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLiveOrders)).BeginInit();
            this.grpLogs.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabPagePositions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).BeginInit();
            this.tabPageTrades.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTradeRecords)).BeginInit();
            this.grpInventory.SuspendLayout();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpConnection
            // 
            this.grpConnection.Controls.Add(this.lblConnectionStatus);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Controls.Add(this.txtTradeAccount);
            this.grpConnection.Controls.Add(this.label6);
            this.grpConnection.Controls.Add(this.txtTradeBrokerID);
            this.grpConnection.Controls.Add(this.label5);
            this.grpConnection.Controls.Add(this.txtTradePwd);
            this.grpConnection.Controls.Add(this.label4);
            this.grpConnection.Controls.Add(this.txtTradeID);
            this.grpConnection.Controls.Add(this.label3);
            this.grpConnection.Controls.Add(this.txtTradePort);
            this.grpConnection.Controls.Add(this.label2);
            this.grpConnection.Controls.Add(this.txtTradeIP);
            this.grpConnection.Controls.Add(this.label1);
            this.grpConnection.Location = new System.Drawing.Point(12, 12);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Size = new System.Drawing.Size(958, 87);
            this.grpConnection.TabIndex = 0;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "連線設定";
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.Red;
            this.lblConnectionStatus.Location = new System.Drawing.Point(769, 25);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(75, 15);
            this.lblConnectionStatus.TabIndex = 13;
            this.lblConnectionStatus.Text = "交易: 未連線";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(850, 21);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(94, 23);
            this.btnConnect.TabIndex = 12;
            this.btnConnect.Text = "連線";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // txtTradeAccount
            // 
            this.txtTradeAccount.Location = new System.Drawing.Point(606, 50);
            this.txtTradeAccount.Name = "txtTradeAccount";
            this.txtTradeAccount.Size = new System.Drawing.Size(146, 23);
            this.txtTradeAccount.TabIndex = 11;
            this.txtTradeAccount.Text = "9100000";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(535, 53);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "帳號:";
            // 
            // txtTradeBrokerID
            // 
            this.txtTradeBrokerID.Location = new System.Drawing.Point(606, 21);
            this.txtTradeBrokerID.Name = "txtTradeBrokerID";
            this.txtTradeBrokerID.Size = new System.Drawing.Size(146, 23);
            this.txtTradeBrokerID.TabIndex = 9;
            this.txtTradeBrokerID.Text = "F002000";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(535, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 15);
            this.label5.TabIndex = 8;
            this.label5.Text = "券商ID:";
            // 
            // txtTradePwd
            // 
            this.txtTradePwd.Location = new System.Drawing.Point(348, 50);
            this.txtTradePwd.Name = "txtTradePwd";
            this.txtTradePwd.PasswordChar = '*';
            this.txtTradePwd.Size = new System.Drawing.Size(169, 23);
            this.txtTradePwd.TabIndex = 7;
            this.txtTradePwd.Text = "12345678";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(287, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "密碼:";
            // 
            // txtTradeID
            // 
            this.txtTradeID.Location = new System.Drawing.Point(348, 21);
            this.txtTradeID.Name = "txtTradeID";
            this.txtTradeID.Size = new System.Drawing.Size(169, 23);
            this.txtTradeID.TabIndex = 5;
            this.txtTradeID.Text = "PAPITEST01";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(287, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "帳號:";
            // 
            // txtTradePort
            // 
            this.txtTradePort.Location = new System.Drawing.Point(78, 50);
            this.txtTradePort.Name = "txtTradePort";
            this.txtTradePort.Size = new System.Drawing.Size(186, 23);
            this.txtTradePort.TabIndex = 3;
            this.txtTradePort.Text = "8000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Port:";
            // 
            // txtTradeIP
            // 
            this.txtTradeIP.Location = new System.Drawing.Point(78, 21);
            this.txtTradeIP.Name = "txtTradeIP";
            this.txtTradeIP.Size = new System.Drawing.Size(186, 23);
            this.txtTradeIP.TabIndex = 1;
            this.txtTradeIP.Text = "10.4.99.71";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "伺服器:";
            // 
            // grpOrderEntry
            // 
            this.grpOrderEntry.Controls.Add(this.label7);
            this.grpOrderEntry.Controls.Add(this.txtQuantity);
            this.grpOrderEntry.Controls.Add(this.numCapital);
            this.grpOrderEntry.Controls.Add(this.label14);
            this.grpOrderEntry.Controls.Add(this.txtSymbol);
            this.grpOrderEntry.Controls.Add(this.numMaxChaseAttempts);
            this.grpOrderEntry.Controls.Add(this.chkChasePartialFills);
            this.grpOrderEntry.Controls.Add(this.label13);
            this.grpOrderEntry.Controls.Add(this.cmbPriceFlag);
            this.grpOrderEntry.Controls.Add(this.label12);
            this.grpOrderEntry.Controls.Add(this.cmbShortSaleType);
            this.grpOrderEntry.Controls.Add(this.label11);
            this.grpOrderEntry.Controls.Add(this.cmbTimeInForce);
            this.grpOrderEntry.Controls.Add(this.label10);
            this.grpOrderEntry.Controls.Add(this.cmbAction);
            this.grpOrderEntry.Controls.Add(this.label9);
            this.grpOrderEntry.Controls.Add(this.txtPrice);
            this.grpOrderEntry.Controls.Add(this.label8);
            this.grpOrderEntry.Controls.Add(this.btnPlaceOrder);
            this.grpOrderEntry.Enabled = false;
            this.grpOrderEntry.Location = new System.Drawing.Point(12, 105);
            this.grpOrderEntry.Name = "grpOrderEntry";
            this.grpOrderEntry.Size = new System.Drawing.Size(958, 115);
            this.grpOrderEntry.TabIndex = 1;
            this.grpOrderEntry.TabStop = false;
            this.grpOrderEntry.Text = "下單介面";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(177, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 15);
            this.label7.TabIndex = 18;
            this.label7.Text = "數量(股):";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(238, 54);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 23);
            this.txtQuantity.TabIndex = 17;
            this.txtQuantity.Text = "1000";
            // 
            // numCapital
            // 
            this.numCapital.DecimalPlaces = 0;
            this.numCapital.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numCapital.Location = new System.Drawing.Point(78, 83);
            this.numCapital.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numCapital.Name = "numCapital";
            this.numCapital.Size = new System.Drawing.Size(260, 23);
            this.numCapital.TabIndex = 16;
            this.numCapital.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCapital.ThousandsSeparator = true;
            this.numCapital.Value = new decimal(new int[] { 100000, 0, 0, 0 });
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(17, 85);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(55, 15);
            this.label14.TabIndex = 15;
            this.label14.Text = "資金:";
            // 
            // txtSymbol
            // 
            this.txtSymbol.Location = new System.Drawing.Point(78, 54);
            this.txtSymbol.Name = "txtSymbol";
            this.txtSymbol.Size = new System.Drawing.Size(80, 23);
            this.txtSymbol.TabIndex = 14;
            this.txtSymbol.Text = "2330";
            // 
            // numMaxChaseAttempts
            // 
            this.numMaxChaseAttempts.Enabled = false;
            this.numMaxChaseAttempts.Location = new System.Drawing.Point(791, 83);
            this.numMaxChaseAttempts.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numMaxChaseAttempts.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxChaseAttempts.Name = "numMaxChaseAttempts";
            this.numMaxChaseAttempts.Size = new System.Drawing.Size(51, 23);
            this.numMaxChaseAttempts.TabIndex = 13;
            this.numMaxChaseAttempts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMaxChaseAttempts.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // chkChasePartialFills
            // 
            this.chkChasePartialFills.AutoSize = true;
            this.chkChasePartialFills.Location = new System.Drawing.Point(625, 85);
            this.chkChasePartialFills.Name = "chkChasePartialFills";
            this.chkChasePartialFills.Size = new System.Drawing.Size(160, 19);
            this.chkChasePartialFills.TabIndex = 12;
            this.chkChasePartialFills.Text = "啟用部分成交追價 (最多";
            this.chkChasePartialFills.UseVisualStyleBackColor = true;
            this.chkChasePartialFills.CheckedChanged += new System.EventHandler(this.chkChasePartialFills_CheckedChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(850, 85);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(31, 15);
            this.label13.TabIndex = 11;
            this.label13.Text = "次)";
            // 
            // cmbPriceFlag
            // 
            this.cmbPriceFlag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriceFlag.FormattingEnabled = true;
            this.cmbPriceFlag.Location = new System.Drawing.Point(791, 54);
            this.cmbPriceFlag.Name = "cmbPriceFlag";
            this.cmbPriceFlag.Size = new System.Drawing.Size(153, 23);
            this.cmbPriceFlag.TabIndex = 10;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(720, 57);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(65, 15);
            this.label12.TabIndex = 9;
            this.label12.Text = "價格類別:";
            // 
            // cmbShortSaleType
            // 
            this.cmbShortSaleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShortSaleType.FormattingEnabled = true;
            this.cmbShortSaleType.Location = new System.Drawing.Point(791, 25);
            this.cmbShortSaleType.Name = "cmbShortSaleType";
            this.cmbShortSaleType.Size = new System.Drawing.Size(153, 23);
            this.cmbShortSaleType.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(720, 28);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 15);
            this.label11.TabIndex = 7;
            this.label11.Text = "賣出類型:";
            // 
            // cmbTimeInForce
            // 
            this.cmbTimeInForce.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTimeInForce.FormattingEnabled = true;
            this.cmbTimeInForce.Location = new System.Drawing.Point(563, 54);
            this.cmbTimeInForce.Name = "cmbTimeInForce";
            this.cmbTimeInForce.Size = new System.Drawing.Size(139, 23);
            this.cmbTimeInForce.TabIndex = 6;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(492, 57);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 15);
            this.label10.TabIndex = 5;
            this.label10.Text = "委託條件:";
            // 
            // cmbAction
            // 
            this.cmbAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAction.FormattingEnabled = true;
            this.cmbAction.Location = new System.Drawing.Point(563, 25);
            this.cmbAction.Name = "cmbAction";
            this.cmbAction.Size = new System.Drawing.Size(139, 23);
            this.cmbAction.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(492, 28);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 15);
            this.label9.TabIndex = 3;
            this.label9.Text = "買賣別:";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(238, 25);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 23);
            this.txtPrice.TabIndex = 2;
            this.txtPrice.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(177, 28);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 15);
            this.label8.TabIndex = 1;
            this.label8.Text = "委託價:";
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPlaceOrder.Location = new System.Drawing.Point(17, 22);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(140, 26);
            this.btnPlaceOrder.TabIndex = 0;
            this.btnPlaceOrder.Text = "送出委託";
            this.btnPlaceOrder.UseVisualStyleBackColor = true;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // grpLiveOrders
            // 
            this.grpLiveOrders.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLiveOrders.Controls.Add(this.dgvLiveOrders);
            this.grpLiveOrders.Controls.Add(this.btnCancelOrder);
            this.grpLiveOrders.Location = new System.Drawing.Point(12, 226);
            this.grpLiveOrders.Name = "grpLiveOrders";
            this.grpLiveOrders.Size = new System.Drawing.Size(958, 200);
            this.grpLiveOrders.TabIndex = 2;
            this.grpLiveOrders.TabStop = false;
            this.grpLiveOrders.Text = "在途委託";
            // 
            // dgvLiveOrders
            // 
            this.dgvLiveOrders.AllowUserToAddRows = false;
            this.dgvLiveOrders.AllowUserToDeleteRows = false;
            this.dgvLiveOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLiveOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLiveOrders.Location = new System.Drawing.Point(17, 22);
            this.dgvLiveOrders.MultiSelect = false;
            this.dgvLiveOrders.Name = "dgvLiveOrders";
            this.dgvLiveOrders.ReadOnly = true;
            this.dgvLiveOrders.RowHeadersWidth = 25;
            this.dgvLiveOrders.RowTemplate.Height = 25;
            this.dgvLiveOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLiveOrders.Size = new System.Drawing.Size(927, 136);
            this.dgvLiveOrders.TabIndex = 1;
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Location = new System.Drawing.Point(17, 164);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(140, 26);
            this.btnCancelOrder.TabIndex = 0;
            this.btnCancelOrder.Text = "取消選中委託";
            this.btnCancelOrder.UseVisualStyleBackColor = true;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // grpInventory (新增)
            // 
            this.grpInventory.Controls.Add(this.btnQueryInventory);
            this.grpInventory.Controls.Add(this.chkAutoQueryInventory);
            this.grpInventory.Location = new System.Drawing.Point(12, 432);
            this.grpInventory.Name = "grpInventory";
            this.grpInventory.Size = new System.Drawing.Size(958, 55);
            this.grpInventory.TabIndex = 3;
            this.grpInventory.TabStop = false;
            this.grpInventory.Text = "中台庫存查詢";
            // 
            // btnQueryInventory
            // 
            this.btnQueryInventory.Location = new System.Drawing.Point(17, 22);
            this.btnQueryInventory.Name = "btnQueryInventory";
            this.btnQueryInventory.Size = new System.Drawing.Size(140, 26);
            this.btnQueryInventory.TabIndex = 0;
            this.btnQueryInventory.Text = "立即查詢庫存";
            this.btnQueryInventory.UseVisualStyleBackColor = true;
            this.btnQueryInventory.Click += new System.EventHandler(this.btnQueryInventory_Click);
            // 
            // chkAutoQueryInventory
            // 
            this.chkAutoQueryInventory.AutoSize = true;
            this.chkAutoQueryInventory.Checked = true;
            this.chkAutoQueryInventory.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoQueryInventory.Location = new System.Drawing.Point(175, 26);
            this.chkAutoQueryInventory.Name = "chkAutoQueryInventory";
            this.chkAutoQueryInventory.Size = new System.Drawing.Size(180, 19);
            this.chkAutoQueryInventory.TabIndex = 1;
            this.chkAutoQueryInventory.Text = "啟用自動查詢 (每30秒)";
            this.chkAutoQueryInventory.UseVisualStyleBackColor = true;
            this.chkAutoQueryInventory.CheckedChanged += new System.EventHandler(this.chkAutoQueryInventory_CheckedChanged);
            // 
            // panelSummary (新增)
            // 
            this.panelSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSummary.Controls.Add(this.lblPositionCount);
            this.panelSummary.Controls.Add(this.lblSyncStatus);
            this.panelSummary.Controls.Add(this.lblUnrealizedPnL);
            this.panelSummary.Controls.Add(this.lblRealizedPnL);
            this.panelSummary.Controls.Add(this.lblNetPnL);
            this.panelSummary.Location = new System.Drawing.Point(12, 493);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(958, 40);
            this.panelSummary.TabIndex = 4;
            // 
            // lblPositionCount
            // 
            this.lblPositionCount.AutoSize = true;
            this.lblPositionCount.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPositionCount.Location = new System.Drawing.Point(15, 12);
            this.lblPositionCount.Name = "lblPositionCount";
            this.lblPositionCount.Size = new System.Drawing.Size(70, 15);
            this.lblPositionCount.TabIndex = 0;
            this.lblPositionCount.Text = "部位數: 0";
            // 
            // lblSyncStatus
            // 
            this.lblSyncStatus.AutoSize = true;
            this.lblSyncStatus.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSyncStatus.Location = new System.Drawing.Point(120, 12);
            this.lblSyncStatus.Name = "lblSyncStatus";
            this.lblSyncStatus.Size = new System.Drawing.Size(130, 15);
            this.lblSyncStatus.TabIndex = 1;
            this.lblSyncStatus.Text = "同步: 0 / 未同步: 0";
            // 
            // lblUnrealizedPnL
            // 
            this.lblUnrealizedPnL.AutoSize = true;
            this.lblUnrealizedPnL.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUnrealizedPnL.Location = new System.Drawing.Point(280, 12);
            this.lblUnrealizedPnL.Name = "lblUnrealizedPnL";
            this.lblUnrealizedPnL.Size = new System.Drawing.Size(85, 15);
            this.lblUnrealizedPnL.TabIndex = 2;
            this.lblUnrealizedPnL.Text = "未實現: $0";
            // 
            // lblRealizedPnL
            // 
            this.lblRealizedPnL.AutoSize = true;
            this.lblRealizedPnL.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRealizedPnL.Location = new System.Drawing.Point(450, 12);
            this.lblRealizedPnL.Name = "lblRealizedPnL";
            this.lblRealizedPnL.Size = new System.Drawing.Size(85, 15);
            this.lblRealizedPnL.TabIndex = 3;
            this.lblRealizedPnL.Text = "已實現: $0";
            // 
            // lblNetPnL
            // 
            this.lblNetPnL.AutoSize = true;
            this.lblNetPnL.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNetPnL.Location = new System.Drawing.Point(620, 11);
            this.lblNetPnL.Name = "lblNetPnL";
            this.lblNetPnL.Size = new System.Drawing.Size(90, 18);
            this.lblNetPnL.TabIndex = 4;
            this.lblNetPnL.Text = "淨損益: $0";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabPagePositions);
            this.tabControlMain.Controls.Add(this.tabPageTrades);
            this.tabControlMain.Location = new System.Drawing.Point(12, 539);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(958, 250);
            this.tabControlMain.TabIndex = 5;
            // 
            // tabPagePositions
            // 
            this.tabPagePositions.Controls.Add(this.dgvPositions);
            this.tabPagePositions.Location = new System.Drawing.Point(4, 24);
            this.tabPagePositions.Name = "tabPagePositions";
            this.tabPagePositions.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePositions.Size = new System.Drawing.Size(950, 222);
            this.tabPagePositions.TabIndex = 0;
            this.tabPagePositions.Text = "當前部位";
            this.tabPagePositions.UseVisualStyleBackColor = true;
            // 
            // dgvPositions
            // 
            this.dgvPositions.AllowUserToAddRows = false;
            this.dgvPositions.AllowUserToDeleteRows = false;
            this.dgvPositions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPositions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPositions.Location = new System.Drawing.Point(6, 6);
            this.dgvPositions.Name = "dgvPositions";
            this.dgvPositions.ReadOnly = true;
            this.dgvPositions.RowHeadersWidth = 25;
            this.dgvPositions.RowTemplate.Height = 25;
            this.dgvPositions.Size = new System.Drawing.Size(938, 210);
            this.dgvPositions.TabIndex = 0;
            // 
            // tabPageTrades
            // 
            this.tabPageTrades.Controls.Add(this.dgvTradeRecords);
            this.tabPageTrades.Location = new System.Drawing.Point(4, 24);
            this.tabPageTrades.Name = "tabPageTrades";
            this.tabPageTrades.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTrades.Size = new System.Drawing.Size(950, 222);
            this.tabPageTrades.TabIndex = 1;
            this.tabPageTrades.Text = "交易記錄";
            this.tabPageTrades.UseVisualStyleBackColor = true;
            // 
            // dgvTradeRecords
            // 
            this.dgvTradeRecords.AllowUserToAddRows = false;
            this.dgvTradeRecords.AllowUserToDeleteRows = false;
            this.dgvTradeRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTradeRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTradeRecords.Location = new System.Drawing.Point(6, 6);
            this.dgvTradeRecords.Name = "dgvTradeRecords";
            this.dgvTradeRecords.ReadOnly = true;
            this.dgvTradeRecords.RowHeadersWidth = 25;
            this.dgvTradeRecords.RowTemplate.Height = 25;
            this.dgvTradeRecords.Size = new System.Drawing.Size(938, 210);
            this.dgvTradeRecords.TabIndex = 0;
            // 
            // grpLogs
            // 
            this.grpLogs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLogs.Controls.Add(this.txtLogs);
            this.grpLogs.Location = new System.Drawing.Point(12, 795);
            this.grpLogs.Name = "grpLogs";
            this.grpLogs.Size = new System.Drawing.Size(958, 150);
            this.grpLogs.TabIndex = 6;
            this.grpLogs.TabStop = false;
            this.grpLogs.Text = "系統日誌";
            // 
            // txtLogs
            // 
            this.txtLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogs.BackColor = System.Drawing.Color.Black;
            this.txtLogs.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLogs.ForeColor = System.Drawing.Color.Lime;
            this.txtLogs.Location = new System.Drawing.Point(6, 22);
            this.txtLogs.Multiline = true;
            this.txtLogs.Name = "txtLogs";
            this.txtLogs.ReadOnly = true;
            this.txtLogs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLogs.Size = new System.Drawing.Size(946, 122);
            this.txtLogs.TabIndex = 0;
            // 
            // KGITradingTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 953);
            this.Controls.Add(this.grpLogs);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.grpInventory);
            this.Controls.Add(this.grpLiveOrders);
            this.Controls.Add(this.grpOrderEntry);
            this.Controls.Add(this.grpConnection);
            this.MinimumSize = new System.Drawing.Size(998, 900);
            this.Name = "KGITradingTestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KGI 交易測試介面 (優化版-支援中台庫存同步)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.KGITradingTestForm_FormClosing);
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpOrderEntry.ResumeLayout(false);
            this.grpOrderEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapital)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxChaseAttempts)).EndInit();
            this.grpLiveOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLiveOrders)).EndInit();
            this.grpLogs.ResumeLayout(false);
            this.grpLogs.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabPagePositions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).EndInit();
            this.tabPageTrades.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTradeRecords)).EndInit();
            this.grpInventory.ResumeLayout(false);
            this.grpInventory.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TextBox txtTradeAccount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTradeBrokerID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTradePwd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTradeID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTradePort;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTradeIP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpOrderEntry;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.NumericUpDown numCapital;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtSymbol;
        private System.Windows.Forms.NumericUpDown numMaxChaseAttempts;
        private System.Windows.Forms.CheckBox chkChasePartialFills;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbPriceFlag;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbShortSaleType;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbTimeInForce;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbAction;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.GroupBox grpLiveOrders;
        private System.Windows.Forms.DataGridView dgvLiveOrders;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.GroupBox grpLogs;
        private System.Windows.Forms.TextBox txtLogs;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPagePositions;
        private System.Windows.Forms.DataGridView dgvPositions;
        private System.Windows.Forms.TabPage tabPageTrades;
        private System.Windows.Forms.DataGridView dgvTradeRecords;
        // [新增] 中台查詢相關控件
        private System.Windows.Forms.GroupBox grpInventory;
        private System.Windows.Forms.Button btnQueryInventory;
        private System.Windows.Forms.CheckBox chkAutoQueryInventory;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblPositionCount;
        private System.Windows.Forms.Label lblSyncStatus;
        private System.Windows.Forms.Label lblUnrealizedPnL;
        private System.Windows.Forms.Label lblRealizedPnL;
        private System.Windows.Forms.Label lblNetPnL;
    }
}