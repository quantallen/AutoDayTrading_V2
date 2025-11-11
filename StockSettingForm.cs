// EnhancedStockSettingsForm.cs - 完整修正版
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DayTradingSystem
{
    public partial class EnhancedStockSettingsForm : Form
    {
        // 公开属性，用于回传最终设定值
        public EnhancedStrategyConfig Config { get; private set; }

        public EnhancedStockSettingsForm(string stockSymbol, string stockName, EnhancedStrategyConfig currentConfig)
        {
            InitializeComponent();

            // 初始化视窗与载入资料
            this.lblStockInfo.Text = $"{stockName} ({stockSymbol})";
            LoadSettings(currentConfig);
            SetupToolTips();
            UpdateControlStates();
        }

        private void LoadSettings(EnhancedStrategyConfig config)
        {
            // 基础设置
            numCapital.Value = config.CapitalAllocation;
            rbDayTradeShort.Checked = config.ShortSaleType == ShortSaleType.DayTradeShort;
            rbSelfShort.Checked = config.ShortSaleType == ShortSaleType.SelfShort;

            switch (config.EntryTimeInForce)
            {
                case TimeInForce.IOC:
                    rbIoc.Checked = true;
                    break;
                case TimeInForce.FOK:
                    rbFok.Checked = true;
                    break;
                default:
                    rbRod.Checked = true;
                    break;
            }

            // 分批挂单设置
            chkBatchEntry.Checked = config.BatchEntry.Enabled;
            numPriceStep.Value = config.BatchEntry.PriceStepPercent;
            numLotsPerStep.Value = config.BatchEntry.LotsPerStep;
            numMaxLots.Value = config.BatchEntry.MaxTotalLots;

            // 新增：最大涨幅百分比
            numMaxRisePercent.Value = Math.Min(config.BatchEntry.MaxRisePercent, 9.0m);

            if (config.BatchEntry.AutoCancelTime.HasValue)
            {
                chkAutoCancel.Checked = true;
                dtpAutoCancelTime.Value = DateTime.Today.Add(config.BatchEntry.AutoCancelTime.Value);
            }
            else
            {
                chkAutoCancel.Checked = false;
            }

            // 停损设置
            chkStopLoss.Checked = config.StopLoss.Enabled;
            numStopLossPercent.Value = config.StopLoss.TriggerPercent;
            chkUseMarketOrder.Checked = config.StopLoss.UseMarketOrder;

            // 分批停利设置
            chkBatchExit.Checked = config.BatchExit.Enabled;
            numBatchCount.Value = config.BatchExit.BatchCount;
            numIntervalSeconds.Value = config.BatchExit.IntervalSeconds;
            dtpExitStartTime.Value = DateTime.Today.Add(config.BatchExit.StartTime);
            dtpExitEndTime.Value = DateTime.Today.Add(config.BatchExit.EndTime);
        }

        private void SetupToolTips()
        {
            // 基础设置提示
            toolTipProvider.SetToolTip(numCapital, "设定此股票单次交易所允许动用的最大资金总额。");
            toolTipProvider.SetToolTip(rbDayTradeShort, "现股当冲卖出：不需借券，但必须在当日收盘前回补。");
            toolTipProvider.SetToolTip(rbSelfShort, "融券卖出：向券商借券卖出，需支付借券相关费用。");
            toolTipProvider.SetToolTip(rbRod, "ROD (Rest of Day)：当日有效单，挂出后直到收盘前都有效。");
            toolTipProvider.SetToolTip(rbIoc, "IOC (Immediate or Cancel)：立即成交，否则取消。\n允许部分成交，未成交部分会立即被取消。");
            toolTipProvider.SetToolTip(rbFok, "FOK (Fill or Kill)：全部成交，否则取消。\n要求委托必须立即以指定价格全部成交，否则整笔委托会被取消。");

            // 分批挂单提示
            toolTipProvider.SetToolTip(chkBatchEntry, "启用后，系统将在昨收价以上按设定的级距分批挂单。");
            toolTipProvider.SetToolTip(numPriceStep, "每个价格级距的涨幅百分比。例如：0.5% 表示每 0.5% 设置一个挂单价格。");
            toolTipProvider.SetToolTip(numLotsPerStep, "每个价格级距挂单的张数。例如：1 表示每个价格挂 1 张（1000股）。");
            toolTipProvider.SetToolTip(numMaxLots, "最大挂单总张数，受资金限制约束。系统会自动计算可挂单数量。");
            toolTipProvider.SetToolTip(numMaxRisePercent, "挂单的最高涨幅百分比限制。\n例如：设定 5% 表示最高挂到昨收价 +5%，\n系统硬性上限为 9%（涨停前）。");
            toolTipProvider.SetToolTip(chkAutoCancel, "启用后，系统将在指定时间自动取消所有未成交的挂单。");
            toolTipProvider.SetToolTip(dtpAutoCancelTime, "自动删除所有未成交挂单的时间点。");

            // 停损提示
            toolTipProvider.SetToolTip(chkStopLoss, "启用后，当价格触及停损条件时，系统将自动平仓。");
            toolTipProvider.SetToolTip(numStopLossPercent, "停损触发百分比。当 Ask 价格超过平均成本此百分比时触发停损。");
            toolTipProvider.SetToolTip(chkUseMarketOrder, "勾选后，停损时使用市价单确保成交；否则使用限价单。");

            // 分批停利提示
            toolTipProvider.SetToolTip(chkBatchExit, "启用后，系统将在指定时间窗口内分批平仓停利。");
            toolTipProvider.SetToolTip(numBatchCount, "将持仓分成几批出场。例如：2 表示分两批平仓。");
            toolTipProvider.SetToolTip(numIntervalSeconds, "每批次之间的间隔秒数。例如：30 表示每 30 秒出一批。");
            toolTipProvider.SetToolTip(dtpExitStartTime, "开始分批停利的时间。");
            toolTipProvider.SetToolTip(dtpExitEndTime, "停利时间窗口结束时间。");
        }

        private void UpdateControlStates()
        {
            // 分批挂单相关控件状态
            bool batchEntryEnabled = chkBatchEntry.Checked;
            numPriceStep.Enabled = batchEntryEnabled;
            numLotsPerStep.Enabled = batchEntryEnabled;
            numMaxLots.Enabled = batchEntryEnabled;
            numMaxRisePercent.Enabled = batchEntryEnabled;  // 新增
            chkAutoCancel.Enabled = batchEntryEnabled;

            bool autoCancelEnabled = batchEntryEnabled && chkAutoCancel.Checked;
            dtpAutoCancelTime.Enabled = autoCancelEnabled;

            // 停损相关控件状态
            bool stopLossEnabled = chkStopLoss.Checked;
            numStopLossPercent.Enabled = stopLossEnabled;
            chkUseMarketOrder.Enabled = stopLossEnabled;

            // 分批停利相关控件状态
            bool batchExitEnabled = chkBatchExit.Checked;
            numBatchCount.Enabled = batchExitEnabled;
            numIntervalSeconds.Enabled = batchExitEnabled;
            dtpExitStartTime.Enabled = batchExitEnabled;
            dtpExitEndTime.Enabled = batchExitEnabled;
        }

        private void chkBatchEntry_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlStates();
        }

        private void chkAutoCancel_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlStates();
        }

        private void chkStopLoss_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlStates();
        }

        private void chkBatchExit_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlStates();
        }

        private void numMaxRisePercent_ValueChanged(object sender, EventArgs e)
        {
            // 确保不超过 9%
            if (numMaxRisePercent.Value > 9.0m)
            {
                numMaxRisePercent.Value = 9.0m;
                MessageBox.Show("最大涨幅不能超过 9% (涨停前限制)", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // 动态计算可挂级距数量并显示提示
            if (chkBatchEntry.Checked && numPriceStep.Value > 0)
            {
                int maxLevels = (int)Math.Floor(numMaxRisePercent.Value / numPriceStep.Value) + 1;
                lblMaxLevelsInfo.Text = $"(可挂 {maxLevels} 个价格级距)";
            }
        }

        private void numPriceStep_ValueChanged(object sender, EventArgs e)
        {
            // 动态更新级距数量提示
            numMaxRisePercent_ValueChanged(sender, e);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // 验证设置
            if (!ValidateSettings())
            {
                return;
            }

            // 构建配置对象
            Config = new EnhancedStrategyConfig
            {
                // 基础设置
                CapitalAllocation = numCapital.Value,
                ShortSaleType = rbDayTradeShort.Checked ? ShortSaleType.DayTradeShort : ShortSaleType.SelfShort,
                EntryTimeInForce = rbIoc.Checked ? TimeInForce.IOC : (rbFok.Checked ? TimeInForce.FOK : TimeInForce.ROD),
                ChasePartialFills = false,
                MaxChaseAttempts = 2,

                // 分批挂单设置
                BatchEntry = new BatchEntryConfig
                {
                    Enabled = chkBatchEntry.Checked,
                    PriceStepPercent = numPriceStep.Value,
                    LotsPerStep = (int)numLotsPerStep.Value,
                    MaxTotalLots = (int)numMaxLots.Value,
                    MaxRisePercent = numMaxRisePercent.Value,  // 新增
                    AutoCancelTime = chkAutoCancel.Checked ? (TimeSpan?)dtpAutoCancelTime.Value.TimeOfDay : null
                },

                // 停损设置
                StopLoss = new StopLossConfig
                {
                    Enabled = chkStopLoss.Checked,
                    TriggerPercent = numStopLossPercent.Value,
                    UseMarketOrder = chkUseMarketOrder.Checked
                },

                // 分批停利设置
                BatchExit = new BatchExitConfig
                {
                    Enabled = chkBatchExit.Checked,
                    BatchCount = (int)numBatchCount.Value,
                    IntervalSeconds = (int)numIntervalSeconds.Value,
                    StartTime = dtpExitStartTime.Value.TimeOfDay,
                    EndTime = dtpExitEndTime.Value.TimeOfDay,
                    TriggerPercent = 0m
                }
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidateSettings()
        {
            // 验证资金配置
            if (numCapital.Value < 100000)
            {
                MessageBox.Show("资金配置不能少于 100,000 元。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabControl.SelectedTab = tabBasic;
                numCapital.Focus();
                return false;
            }

            // 验证分批挂单设置
            if (chkBatchEntry.Checked)
            {
                if (numPriceStep.Value <= 0)
                {
                    MessageBox.Show("价格级距必须大于 0。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabEntry;
                    numPriceStep.Focus();
                    return false;
                }

                if (numLotsPerStep.Value <= 0)
                {
                    MessageBox.Show("每级距张数必须大于 0。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabEntry;
                    numLotsPerStep.Focus();
                    return false;
                }

                // 验证最大涨幅
                if (numMaxRisePercent.Value <= 0 || numMaxRisePercent.Value > 9.0m)
                {
                    MessageBox.Show("最大涨幅必须在 0.1% 到 9% 之间。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabEntry;
                    numMaxRisePercent.Focus();
                    return false;
                }

                // 验证价格级距不能大于最大涨幅
                if (numPriceStep.Value > numMaxRisePercent.Value)
                {
                    MessageBox.Show($"价格级距 ({numPriceStep.Value}%) 不能大于最大涨幅 ({numMaxRisePercent.Value}%)。",
                        "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabEntry;
                    numPriceStep.Focus();
                    return false;
                }

                // 验证资金是否足够
                decimal minPrice = 10m; // 假设最低价格
                decimal avgPriceEstimate = minPrice * (1 + numMaxRisePercent.Value / 100m / 2m); // 估算平均价格
                decimal requiredCapital = avgPriceEstimate * (decimal)numLotsPerStep.Value * 1000m;

                if (requiredCapital > numCapital.Value)
                {
                    MessageBox.Show($"单级距所需资金 (约 {requiredCapital:N0}) 可能超过配置的总资金 ({numCapital.Value:N0})，\n" +
                        $"建议调整每级距张数或增加资金配置。",
                        "资金警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // 显示预估信息
                int estimatedLevels = (int)Math.Floor(numMaxRisePercent.Value / numPriceStep.Value) + 1;
                int estimatedTotalLots = Math.Min(estimatedLevels * (int)numLotsPerStep.Value, (int)numMaxLots.Value);
                decimal estimatedCapital = avgPriceEstimate * estimatedTotalLots * 1000m;

                var result = MessageBox.Show(
                    $"预估挂单配置：\n" +
                    $"• 价格级距数量：{estimatedLevels} 个\n" +
                    $"• 预计总张数：{estimatedTotalLots} 张\n" +
                    $"• 预计使用资金：{estimatedCapital:N0} 元\n" +
                    $"• 涨幅范围：0% ~ {numMaxRisePercent.Value}%\n\n" +
                    $"是否确认此配置？",
                    "挂单预估",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.No)
                {
                    return false;
                }
            }

            // 验证停损设置
            if (chkStopLoss.Checked)
            {
                if (numStopLossPercent.Value <= 0 || numStopLossPercent.Value > 15)
                {
                    MessageBox.Show("停损百分比应该在 0.1% 到 15% 之间。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabExit;
                    numStopLossPercent.Focus();
                    return false;
                }
            }

            // 验证分批停利设置
            if (chkBatchExit.Checked)
            {
                if (numBatchCount.Value <= 0)
                {
                    MessageBox.Show("分批次数必须大于 0。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabExit;
                    numBatchCount.Focus();
                    return false;
                }

                if (dtpExitStartTime.Value.TimeOfDay >= dtpExitEndTime.Value.TimeOfDay)
                {
                    MessageBox.Show("停利开始时间必须早于结束时间。", "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabExit;
                    dtpExitStartTime.Focus();
                    return false;
                }

                // 验证时间窗口是否足够
                TimeSpan totalWindow = dtpExitEndTime.Value.TimeOfDay - dtpExitStartTime.Value.TimeOfDay;
                int requiredSeconds = ((int)numBatchCount.Value - 1) * (int)numIntervalSeconds.Value;

                if (totalWindow.TotalSeconds < requiredSeconds)
                {
                    MessageBox.Show($"停利时间窗口不足。\n需要至少 {requiredSeconds} 秒，但只有 {(int)totalWindow.TotalSeconds} 秒。\n" +
                        $"请增加时间窗口或减少批次数/间隔时间。",
                        "设置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tabControl.SelectedTab = tabExit;
                    return false;
                }
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}