// EnhancedStockSettingsForm.Designer.cs - 完整版本
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DayTradingSystem
{
    partial class EnhancedStockSettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblStockInfo;
        private TabControl tabControl;
        private TabPage tabBasic;
        private TabPage tabEntry;
        private TabPage tabExit;
        private Button btnOk;
        private Button btnCancel;
        private ToolTip toolTipProvider;

        // 基础设置控件
        private Label lblCapital;
        private NumericUpDown numCapital;
        private GroupBox grpShortType;
        private RadioButton rbDayTradeShort;
        private RadioButton rbSelfShort;
        private GroupBox grpTimeInForce;
        private RadioButton rbRod;
        private RadioButton rbIoc;
        private RadioButton rbFok;

        // 分批挂单设置控件
        private CheckBox chkBatchEntry;
        private Label lblPriceStep;
        private NumericUpDown numPriceStep;
        private Label lblLotsPerStep;
        private NumericUpDown numLotsPerStep;
        private Label lblMaxLots;
        private NumericUpDown numMaxLots;
        private Label lblMaxRisePercent;
        private NumericUpDown numMaxRisePercent;
        private Label lblMaxLevelsInfo;
        private Label lblEntryStartTime;
        private DateTimePicker dtpEntryStartTime;
        private Label lblEntryEndTime;
        private DateTimePicker dtpEntryEndTime;
        private CheckBox chkAutoCancel;
        private DateTimePicker dtpAutoCancelTime;

        // 停损设置控件
        private CheckBox chkStopLoss;
        private Label lblStopLossPercent;
        private NumericUpDown numStopLossPercent;
        private CheckBox chkUseMarketOrder;

        // 分批停利设置控件
        private CheckBox chkBatchExit;
        private Label lblBatchCount;
        private NumericUpDown numBatchCount;
        private Label lblIntervalSeconds;
        private NumericUpDown numIntervalSeconds;
        private Label lblExitStartTime;
        private DateTimePicker dtpExitStartTime;
        private Label lblExitEndTime;
        private DateTimePicker dtpExitEndTime;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblStockInfo = new Label();
            this.tabControl = new TabControl();
            this.tabBasic = new TabPage();
            this.tabEntry = new TabPage();
            this.tabExit = new TabPage();
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.toolTipProvider = new ToolTip(this.components);

            // 基础设置控件
            this.lblCapital = new Label();
            this.numCapital = new NumericUpDown();
            this.grpShortType = new GroupBox();
            this.rbDayTradeShort = new RadioButton();
            this.rbSelfShort = new RadioButton();
            this.grpTimeInForce = new GroupBox();
            this.rbRod = new RadioButton();
            this.rbIoc = new RadioButton();
            this.rbFok = new RadioButton();

            // 分批挂单设置控件
            this.chkBatchEntry = new CheckBox();
            this.lblPriceStep = new Label();
            this.numPriceStep = new NumericUpDown();
            this.lblLotsPerStep = new Label();
            this.numLotsPerStep = new NumericUpDown();
            this.lblMaxLots = new Label();
            this.numMaxLots = new NumericUpDown();
            this.lblMaxRisePercent = new Label();
            this.numMaxRisePercent = new NumericUpDown();
            this.lblMaxLevelsInfo = new Label();
            this.lblEntryStartTime = new Label();
            this.dtpEntryStartTime = new DateTimePicker();
            this.lblEntryEndTime = new Label();
            this.dtpEntryEndTime = new DateTimePicker();
            this.chkAutoCancel = new CheckBox();
            this.dtpAutoCancelTime = new DateTimePicker();

            // 停损设置控件
            this.chkStopLoss = new CheckBox();
            this.lblStopLossPercent = new Label();
            this.numStopLossPercent = new NumericUpDown();
            this.chkUseMarketOrder = new CheckBox();

            // 分批停利设置控件
            this.chkBatchExit = new CheckBox();
            this.lblBatchCount = new Label();
            this.numBatchCount = new NumericUpDown();
            this.lblIntervalSeconds = new Label();
            this.numIntervalSeconds = new NumericUpDown();
            this.lblExitStartTime = new Label();
            this.dtpExitStartTime = new DateTimePicker();
            this.lblExitEndTime = new Label();
            this.dtpExitEndTime = new DateTimePicker();

            this.tabControl.SuspendLayout();
            this.tabBasic.SuspendLayout();
            this.tabEntry.SuspendLayout();
            this.tabExit.SuspendLayout();
            this.grpShortType.SuspendLayout();
            this.grpTimeInForce.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapital)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLotsPerStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxLots)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRisePercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStopLossPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBatchCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIntervalSeconds)).BeginInit();
            this.SuspendLayout();

            // Form 设置
            this.AutoScaleDimensions = new SizeF(8F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(650, 580);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "股票策略設置";
            this.Font = new Font("Microsoft JhengHei", 9F);

            // lblStockInfo
            this.lblStockInfo.AutoSize = false;
            this.lblStockInfo.Font = new Font("Microsoft JhengHei", 12F, FontStyle.Bold);
            this.lblStockInfo.Location = new Point(12, 12);
            this.lblStockInfo.Size = new Size(626, 35);
            this.lblStockInfo.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStockInfo.BackColor = Color.FromArgb(240, 240, 240);
            this.lblStockInfo.BorderStyle = BorderStyle.FixedSingle;
            this.lblStockInfo.Text = "股票名稱 (代碼)";

            // tabControl
            this.tabControl.Location = new Point(12, 55);
            this.tabControl.Size = new Size(626, 460);
            this.tabControl.Controls.Add(this.tabBasic);
            this.tabControl.Controls.Add(this.tabEntry);
            this.tabControl.Controls.Add(this.tabExit);

            // tabBasic
            this.tabBasic.Text = "基礎設置";
            this.tabBasic.UseVisualStyleBackColor = true;
            this.tabBasic.Padding = new Padding(15);

            // lblCapital
            this.lblCapital.Location = new Point(25, 25);
            this.lblCapital.Size = new Size(120, 25);
            this.lblCapital.Text = "資金配置 (元):";
            this.lblCapital.TextAlign = ContentAlignment.MiddleRight;
            this.lblCapital.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);

            // numCapital
            this.numCapital.Location = new Point(155, 25);
            this.numCapital.Size = new Size(180, 25);
            this.numCapital.Minimum = 10000;
            this.numCapital.Maximum = 100000000;
            this.numCapital.Increment = 10000;
            this.numCapital.Value = 1000000;
            this.numCapital.ThousandsSeparator = true;
            this.numCapital.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);

            // grpShortType
            this.grpShortType.Location = new Point(25, 70);
            this.grpShortType.Size = new Size(560, 90);
            this.grpShortType.Text = "做空類型";
            this.grpShortType.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            this.grpShortType.Controls.Add(this.rbDayTradeShort);
            this.grpShortType.Controls.Add(this.rbSelfShort);

            // rbDayTradeShort
            this.rbDayTradeShort.Location = new Point(25, 30);
            this.rbDayTradeShort.Size = new Size(500, 25);
            this.rbDayTradeShort.Text = "現股當沖賣出 (不需借券，當日回補)";
            this.rbDayTradeShort.Font = new Font("Microsoft JhengHei", 9F);
            this.rbDayTradeShort.Checked = true;

            // rbSelfShort
            this.rbSelfShort.Location = new Point(25, 58);
            this.rbSelfShort.Size = new Size(500, 25);
            this.rbSelfShort.Text = "融券賣出 (需借券，有利息費用)";
            this.rbSelfShort.Font = new Font("Microsoft JhengHei", 9F);

            // grpTimeInForce
            this.grpTimeInForce.Location = new Point(25, 175);
            this.grpTimeInForce.Size = new Size(560, 120);
            this.grpTimeInForce.Text = "委託條件";
            this.grpTimeInForce.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            this.grpTimeInForce.Controls.Add(this.rbRod);
            this.grpTimeInForce.Controls.Add(this.rbIoc);
            this.grpTimeInForce.Controls.Add(this.rbFok);

            // rbRod
            this.rbRod.Location = new Point(25, 30);
            this.rbRod.Size = new Size(500, 25);
            this.rbRod.Text = "ROD - 當日有效 (掛單直到收盤)";
            this.rbRod.Font = new Font("Microsoft JhengHei", 9F);
            this.rbRod.Checked = true;

            // rbIoc
            this.rbIoc.Location = new Point(25, 58);
            this.rbIoc.Size = new Size(500, 25);
            this.rbIoc.Text = "IOC - 立即成交否則取消 (允許部分成交)";
            this.rbIoc.Font = new Font("Microsoft JhengHei", 9F);

            // rbFok
            this.rbFok.Location = new Point(25, 86);
            this.rbFok.Size = new Size(500, 25);
            this.rbFok.Text = "FOK - 全部成交否則取消 (不允許部分成交)";
            this.rbFok.Font = new Font("Microsoft JhengHei", 9F);

            this.tabBasic.Controls.Add(this.lblCapital);
            this.tabBasic.Controls.Add(this.numCapital);
            this.tabBasic.Controls.Add(this.grpShortType);
            this.tabBasic.Controls.Add(this.grpTimeInForce);

            // tabEntry
            this.tabEntry.Text = "進場設置";
            this.tabEntry.UseVisualStyleBackColor = true;
            this.tabEntry.Padding = new Padding(15);
            this.tabEntry.AutoScroll = true;

            int yPos = 20;

            // chkBatchEntry
            this.chkBatchEntry.Location = new Point(25, yPos);
            this.chkBatchEntry.Size = new Size(200, 30);
            this.chkBatchEntry.Text = "✓ 啟用分批掛單";
            this.chkBatchEntry.Font = new Font("Microsoft JhengHei", 10F, FontStyle.Bold);
            this.chkBatchEntry.ForeColor = Color.DarkBlue;
            this.chkBatchEntry.CheckedChanged += chkBatchEntry_CheckedChanged;
            yPos += 40;

            // lblPriceStep
            this.lblPriceStep.Location = new Point(45, yPos);
            this.lblPriceStep.Size = new Size(130, 25);
            this.lblPriceStep.Text = "價格級距 (%):";
            this.lblPriceStep.TextAlign = ContentAlignment.MiddleRight;

            // numPriceStep
            this.numPriceStep.Location = new Point(185, yPos);
            this.numPriceStep.Size = new Size(100, 25);
            this.numPriceStep.Minimum = 0.1m;
            this.numPriceStep.Maximum = 10m;
            this.numPriceStep.DecimalPlaces = 2;
            this.numPriceStep.Increment = 0.1m;
            this.numPriceStep.Value = 0.5m;
            this.numPriceStep.ValueChanged += numPriceStep_ValueChanged;
            yPos += 35;

            // lblLotsPerStep
            this.lblLotsPerStep.Location = new Point(45, yPos);
            this.lblLotsPerStep.Size = new Size(130, 25);
            this.lblLotsPerStep.Text = "每級距張數:";
            this.lblLotsPerStep.TextAlign = ContentAlignment.MiddleRight;

            // numLotsPerStep
            this.numLotsPerStep.Location = new Point(185, yPos);
            this.numLotsPerStep.Size = new Size(100, 25);
            this.numLotsPerStep.Minimum = 1;
            this.numLotsPerStep.Maximum = 100;
            this.numLotsPerStep.Value = 1;
            this.numLotsPerStep.ValueChanged += numLotsPerStep_ValueChanged;
            yPos += 35;

            // lblMaxLots
            this.lblMaxLots.Location = new Point(45, yPos);
            this.lblMaxLots.Size = new Size(130, 25);
            this.lblMaxLots.Text = "最大總張數:";
            this.lblMaxLots.TextAlign = ContentAlignment.MiddleRight;

            // numMaxLots
            this.numMaxLots.Location = new Point(185, yPos);
            this.numMaxLots.Size = new Size(100, 25);
            this.numMaxLots.Minimum = 1;
            this.numMaxLots.Maximum = 1000;
            this.numMaxLots.Value = 10;
            this.numMaxLots.ValueChanged += numMaxLots_ValueChanged;
            yPos += 35;

            // lblMaxRisePercent
            this.lblMaxRisePercent.Location = new Point(45, yPos);
            this.lblMaxRisePercent.Size = new Size(130, 25);
            this.lblMaxRisePercent.Text = "最高漲幅 (%):";
            this.lblMaxRisePercent.TextAlign = ContentAlignment.MiddleRight;
            this.lblMaxRisePercent.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            this.lblMaxRisePercent.ForeColor = Color.DarkRed;

            // numMaxRisePercent
            this.numMaxRisePercent.Location = new Point(185, yPos);
            this.numMaxRisePercent.Size = new Size(100, 25);
            this.numMaxRisePercent.Minimum = 0.1m;
            this.numMaxRisePercent.Maximum = 9.0m;
            this.numMaxRisePercent.DecimalPlaces = 2;
            this.numMaxRisePercent.Increment = 0.5m;
            this.numMaxRisePercent.Value = 5.0m;
            this.numMaxRisePercent.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            this.numMaxRisePercent.ForeColor = Color.DarkRed;
            this.numMaxRisePercent.ValueChanged += numMaxRisePercent_ValueChanged;

            // lblMaxLevelsInfo
            this.lblMaxLevelsInfo.Location = new Point(295, yPos);
            this.lblMaxLevelsInfo.Size = new Size(280, 25);
            this.lblMaxLevelsInfo.Text = "(可掛 11 個級距)";
            this.lblMaxLevelsInfo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblMaxLevelsInfo.ForeColor = Color.Gray;
            yPos += 40;

            // lblEntryStartTime
            this.lblEntryStartTime.Location = new Point(45, yPos);
            this.lblEntryStartTime.Size = new Size(130, 25);
            this.lblEntryStartTime.Text = "進場開始時間:";
            this.lblEntryStartTime.TextAlign = ContentAlignment.MiddleRight;

            // dtpEntryStartTime
            this.dtpEntryStartTime.Location = new Point(185, yPos);
            this.dtpEntryStartTime.Size = new Size(120, 25);
            this.dtpEntryStartTime.Format = DateTimePickerFormat.Time;
            this.dtpEntryStartTime.ShowUpDown = true;
            this.dtpEntryStartTime.Value = DateTime.Today.AddHours(9).AddMinutes(0).AddSeconds(10);
            yPos += 35;

            // lblEntryEndTime
            this.lblEntryEndTime.Location = new Point(45, yPos);
            this.lblEntryEndTime.Size = new Size(130, 25);
            this.lblEntryEndTime.Text = "進場結束時間:";
            this.lblEntryEndTime.TextAlign = ContentAlignment.MiddleRight;

            // dtpEntryEndTime
            this.dtpEntryEndTime.Location = new Point(185, yPos);
            this.dtpEntryEndTime.Size = new Size(120, 25);
            this.dtpEntryEndTime.Format = DateTimePickerFormat.Time;
            this.dtpEntryEndTime.ShowUpDown = true;
            this.dtpEntryEndTime.Value = DateTime.Today.AddHours(9).AddMinutes(5);
            yPos += 40;

            // chkAutoCancel
            this.chkAutoCancel.Location = new Point(45, yPos);
            this.chkAutoCancel.Size = new Size(130, 25);
            this.chkAutoCancel.Text = "自動刪單";
            this.chkAutoCancel.Font = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            this.chkAutoCancel.CheckedChanged += chkAutoCancel_CheckedChanged;

            // dtpAutoCancelTime
            this.dtpAutoCancelTime.Location = new Point(185, yPos);
            this.dtpAutoCancelTime.Size = new Size(120, 25);
            this.dtpAutoCancelTime.Format = DateTimePickerFormat.Time;
            this.dtpAutoCancelTime.ShowUpDown = true;
            this.dtpAutoCancelTime.Value = DateTime.Today.AddHours(9).AddMinutes(30);

            this.tabEntry.Controls.Add(this.chkBatchEntry);
            this.tabEntry.Controls.Add(this.lblPriceStep);
            this.tabEntry.Controls.Add(this.numPriceStep);
            this.tabEntry.Controls.Add(this.lblLotsPerStep);
            this.tabEntry.Controls.Add(this.numLotsPerStep);
            this.tabEntry.Controls.Add(this.lblMaxLots);
            this.tabEntry.Controls.Add(this.numMaxLots);
            this.tabEntry.Controls.Add(this.lblMaxRisePercent);
            this.tabEntry.Controls.Add(this.numMaxRisePercent);
            this.tabEntry.Controls.Add(this.lblMaxLevelsInfo);
            this.tabEntry.Controls.Add(this.lblEntryStartTime);
            this.tabEntry.Controls.Add(this.dtpEntryStartTime);
            this.tabEntry.Controls.Add(this.lblEntryEndTime);
            this.tabEntry.Controls.Add(this.dtpEntryEndTime);
            this.tabEntry.Controls.Add(this.chkAutoCancel);
            this.tabEntry.Controls.Add(this.dtpAutoCancelTime);

            // tabExit
            this.tabExit.Text = "出場設置";
            this.tabExit.UseVisualStyleBackColor = true;
            this.tabExit.Padding = new Padding(15);

            yPos = 20;

            // chkStopLoss
            this.chkStopLoss.Location = new Point(25, yPos);
            this.chkStopLoss.Size = new Size(250, 30);
            this.chkStopLoss.Text = "✓ 啟用停損";
            this.chkStopLoss.Font = new Font("Microsoft JhengHei", 10F, FontStyle.Bold);
            this.chkStopLoss.ForeColor = Color.DarkRed;
            this.chkStopLoss.CheckedChanged += chkStopLoss_CheckedChanged;
            yPos += 40;

            // lblStopLossPercent
            this.lblStopLossPercent.Location = new Point(45, yPos);
            this.lblStopLossPercent.Size = new Size(140, 25);
            this.lblStopLossPercent.Text = "停損百分比 (%):";
            this.lblStopLossPercent.TextAlign = ContentAlignment.MiddleRight;

            // numStopLossPercent
            this.numStopLossPercent.Location = new Point(195, yPos);
            this.numStopLossPercent.Size = new Size(100, 25);
            this.numStopLossPercent.Minimum = 0.5m;
            this.numStopLossPercent.Maximum = 20m;
            this.numStopLossPercent.DecimalPlaces = 1;
            this.numStopLossPercent.Increment = 0.5m;
            this.numStopLossPercent.Value = 9.0m;
            yPos += 35;

            // chkUseMarketOrder
            this.chkUseMarketOrder.Location = new Point(45, yPos);
            this.chkUseMarketOrder.Size = new Size(250, 25);
            this.chkUseMarketOrder.Text = "使用市價單停損";
            this.chkUseMarketOrder.Checked = true;
            yPos += 45;

            // chkBatchExit
            this.chkBatchExit.Location = new Point(25, yPos);
            this.chkBatchExit.Size = new Size(250, 30);
            this.chkBatchExit.Text = "✓ 啟用分批停利";
            this.chkBatchExit.Font = new Font("Microsoft JhengHei", 10F, FontStyle.Bold);
            this.chkBatchExit.ForeColor = Color.DarkGreen;
            this.chkBatchExit.CheckedChanged += chkBatchExit_CheckedChanged;
            yPos += 40;

            // lblBatchCount
            this.lblBatchCount.Location = new Point(45, yPos);
            this.lblBatchCount.Size = new Size(140, 25);
            this.lblBatchCount.Text = "分批次數:";
            this.lblBatchCount.TextAlign = ContentAlignment.MiddleRight;

            // numBatchCount
            this.numBatchCount.Location = new Point(195, yPos);
            this.numBatchCount.Size = new Size(100, 25);
            this.numBatchCount.Minimum = 1;
            this.numBatchCount.Maximum = 10;
            this.numBatchCount.Value = 2;
            yPos += 35;

            // lblIntervalSeconds
            this.lblIntervalSeconds.Location = new Point(45, yPos);
            this.lblIntervalSeconds.Size = new Size(140, 25);
            this.lblIntervalSeconds.Text = "間隔秒數:";
            this.lblIntervalSeconds.TextAlign = ContentAlignment.MiddleRight;

            // numIntervalSeconds
            this.numIntervalSeconds.Location = new Point(195, yPos);
            this.numIntervalSeconds.Size = new Size(100, 25);
            this.numIntervalSeconds.Minimum = 5;
            this.numIntervalSeconds.Maximum = 300;
            this.numIntervalSeconds.Increment = 5;
            this.numIntervalSeconds.Value = 30;
            yPos += 35;

            // lblExitStartTime
            this.lblExitStartTime.Location = new Point(45, yPos);
            this.lblExitStartTime.Size = new Size(140, 25);
            this.lblExitStartTime.Text = "開始時間:";
            this.lblExitStartTime.TextAlign = ContentAlignment.MiddleRight;

            // dtpExitStartTime
            this.dtpExitStartTime.Location = new Point(195, yPos);
            this.dtpExitStartTime.Size = new Size(120, 25);
            this.dtpExitStartTime.Format = DateTimePickerFormat.Time;
            this.dtpExitStartTime.ShowUpDown = true;
            this.dtpExitStartTime.Value = DateTime.Today.AddHours(13).AddMinutes(20);
            yPos += 35;

            // lblExitEndTime
            this.lblExitEndTime.Location = new Point(45, yPos);
            this.lblExitEndTime.Size = new Size(140, 25);
            this.lblExitEndTime.Text = "結束時間:";
            this.lblExitEndTime.TextAlign = ContentAlignment.MiddleRight;

            // dtpExitEndTime
            this.dtpExitEndTime.Location = new Point(195, yPos);
            this.dtpExitEndTime.Size = new Size(120, 25);
            this.dtpExitEndTime.Format = DateTimePickerFormat.Time;
            this.dtpExitEndTime.ShowUpDown = true;
            this.dtpExitEndTime.Value = DateTime.Today.AddHours(13).AddMinutes(25);

            this.tabExit.Controls.Add(this.chkStopLoss);
            this.tabExit.Controls.Add(this.lblStopLossPercent);
            this.tabExit.Controls.Add(this.numStopLossPercent);
            this.tabExit.Controls.Add(this.chkUseMarketOrder);
            this.tabExit.Controls.Add(this.chkBatchExit);
            this.tabExit.Controls.Add(this.lblBatchCount);
            this.tabExit.Controls.Add(this.numBatchCount);
            this.tabExit.Controls.Add(this.lblIntervalSeconds);
            this.tabExit.Controls.Add(this.numIntervalSeconds);
            this.tabExit.Controls.Add(this.lblExitStartTime);
            this.tabExit.Controls.Add(this.dtpExitStartTime);
            this.tabExit.Controls.Add(this.lblExitEndTime);
            this.tabExit.Controls.Add(this.dtpExitEndTime);

            // btnOk
            this.btnOk.Location = new Point(370, 525);
            this.btnOk.Size = new Size(130, 40);
            this.btnOk.Text = "確定";
            this.btnOk.Font = new Font("Microsoft JhengHei", 10F, FontStyle.Bold);
            this.btnOk.BackColor = Color.FromArgb(70, 130, 180);
            this.btnOk.ForeColor = Color.White;
            this.btnOk.FlatStyle = FlatStyle.Flat;
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += btnOk_Click;

            // btnCancel
            this.btnCancel.Location = new Point(508, 525);
            this.btnCancel.Size = new Size(130, 40);
            this.btnCancel.Text = "取消";
            this.btnCancel.Font = new Font("Microsoft JhengHei", 10F, FontStyle.Bold);
            this.btnCancel.BackColor = Color.FromArgb(169, 169, 169);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += btnCancel_Click;

            // Form
            this.Controls.Add(this.lblStockInfo);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);

            this.tabControl.ResumeLayout(false);
            this.tabBasic.ResumeLayout(false);
            this.tabEntry.ResumeLayout(false);
            this.tabExit.ResumeLayout(false);
            this.grpShortType.ResumeLayout(false);
            this.grpTimeInForce.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numCapital)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLotsPerStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxLots)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRisePercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStopLossPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBatchCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIntervalSeconds)).EndInit();
            this.ResumeLayout(false);
        }
    }
}