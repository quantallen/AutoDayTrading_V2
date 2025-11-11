// TradingModels.cs - 完整修正版 (移除所有重複定義)
using System;
using System.Collections.Generic;
using Package;  // 引用 KGI Package

namespace DayTradingSystem
{
    #region 枚舉定義

    /// <summary>
    /// 做空交易類型
    /// </summary>
    public enum ShortSaleType
    {
        /// <summary>
        /// 融券賣出
        /// </summary>
        SelfShort,
        /// <summary>
        /// 現股當沖賣出
        /// </summary>
        DayTradeShort
    }

    /// <summary>
    /// 委託條件 (有效期別)
    /// </summary>
    public enum TimeInForce
    {
        /// <summary>
        /// 當日有效 (Rest of Day)
        /// </summary>
        ROD,
        /// <summary>
        /// 立即成交否則取消 (Immediate or Cancel)
        /// </summary>
        IOC,
        /// <summary>
        /// 全部成交否則取消 (Fill or Kill)
        /// </summary>
        FOK
    }

    /// <summary>
    /// 交易訊號動作
    /// </summary>
    public enum TradeAction
    {
        None,
        Buy,
        Sell,
        OpenShort,
        CloseShort,
        Info
    }

    #endregion

    #region 策略配置類別

    /// <summary>
    /// 分批挂单策略配置
    /// </summary>
    public class BatchEntryConfig
    {
        /// <summary>
        /// 是否启用分批挂单
        /// </summary>
        public bool Enabled { get; set; } = false;

        /// <summary>
        /// 每个价格级距的涨幅百分比 (例如 0.5 代表 0.5%)
        /// </summary>
        public decimal PriceStepPercent { get; set; } = 0.5m;

        /// <summary>
        /// 每个价格级距挂单的张数
        /// </summary>
        public int LotsPerStep { get; set; } = 1;

        /// <summary>
        /// 最大挂单总数 (受资金限制)
        /// </summary>
        public int MaxTotalLots { get; set; } = 10;

        /// <summary>
        /// 最大涨幅百分比限制 (例如 9 代表最高挂到昨收+9%)
        /// 硬性上限为9%，即使设定超过9%也会被限制为9%
        /// </summary>
        public decimal MaxRisePercent { get; set; } = 9.0m;

        /// <summary>
        /// 自动删单时间 (例如 "09:30:00")
        /// </summary>
        public TimeSpan? AutoCancelTime { get; set; } = new TimeSpan(9, 30, 0);

        /// <summary>
        /// 开始挂单时间
        /// </summary>
        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 10);

        /// <summary>
        /// 挂单结束时间
        /// </summary>
        public TimeSpan EndTime { get; set; } = new TimeSpan(9, 5, 0);
    }

    /// <summary>
    /// 停损配置
    /// </summary>
    public class StopLossConfig
    {
        /// <summary>
        /// 是否启用停损
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 停损触发百分比 (例如 9 代表 9%)
        /// </summary>
        public decimal TriggerPercent { get; set; } = 9.0m;

        /// <summary>
        /// 停损时使用市价单
        /// </summary>
        public bool UseMarketOrder { get; set; } = true;
    }

    /// <summary>
    /// 分批停利配置
    /// </summary>
    public class BatchExitConfig
    {
        /// <summary>
        /// 是否启用分批停利
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 开始停利时间
        /// </summary>
        public TimeSpan StartTime { get; set; } = new TimeSpan(13, 20, 0);

        /// <summary>
        /// 结束停利时间
        /// </summary>
        public TimeSpan EndTime { get; set; } = new TimeSpan(13, 25, 0);

        /// <summary>
        /// 分批次数 (例如 2 代表分2次出场)
        /// </summary>
        public int BatchCount { get; set; } = 2;

        /// <summary>
        /// 每批次间隔秒数
        /// </summary>
        public int IntervalSeconds { get; set; } = 30;

        /// <summary>
        /// 停利触发百分比 (可选，0表示不考虑价格只看时间)
        /// </summary>
        public decimal TriggerPercent { get; set; } = 0m;
    }

    /// <summary>
    /// 扩展的策略配置
    /// </summary>
    public class EnhancedStrategyConfig
    {
        /// <summary>
        /// 基础配置
        /// </summary>
        public decimal CapitalAllocation { get; set; } = 1000000m;
        public ShortSaleType ShortSaleType { get; set; } = ShortSaleType.DayTradeShort;
        public TimeInForce EntryTimeInForce { get; set; } = TimeInForce.ROD;
        public bool ChasePartialFills { get; set; } = false;
        public int MaxChaseAttempts { get; set; } = 2;

        /// <summary>
        /// 分批挂单配置
        /// </summary>
        public BatchEntryConfig BatchEntry { get; set; } = new BatchEntryConfig();

        /// <summary>
        /// 停损配置
        /// </summary>
        public StopLossConfig StopLoss { get; set; } = new StopLossConfig();

        /// <summary>
        /// 分批停利配置
        /// </summary>
        public BatchExitConfig BatchExit { get; set; } = new BatchExitConfig();
    }

    #endregion

    #region 交易訊號與部位

    /// <summary>
    /// 交易訊號
    /// </summary>
    public class TradeSignal
    {
        public string Symbol { get; set; }
        public TradeAction Action { get; set; }
        public string Reason { get; set; }
        public decimal Price { get; set; }
        public int Volume { get; set; }
        public DateTime Time { get; set; }
    }

    /// <summary>
    /// 理論部位追踪
    /// </summary>
    public class TheoreticalPosition
    {
        /// <summary>
        /// 股票代号
        /// </summary>
        public string Symbol { get; set; }

        /// <summary>
        /// 理論持仓数量
        /// </summary>
        public int TheoreticalQty { get; set; }

        /// <summary>
        /// 已确认成交数量
        /// </summary>
        public int ConfirmedQty { get; set; }

        /// <summary>
        /// 待确认数量
        /// </summary>
        public int PendingQty => TheoreticalQty - ConfirmedQty;

        /// <summary>
        /// 理論平均价格
        /// </summary>
        public decimal TheoreticalAvgPrice { get; set; }

        /// <summary>
        /// 实际平均价格
        /// </summary>
        public decimal ActualAvgPrice { get; set; }

        /// <summary>
        /// 挂单记录
        /// </summary>
        public List<PendingOrderInfo> PendingOrders { get; set; } = new List<PendingOrderInfo>();

        /// <summary>
        /// 已成交记录
        /// </summary>
        public List<FilledOrderInfo> FilledOrders { get; set; } = new List<FilledOrderInfo>();
    }

    /// <summary>
    /// 挂单信息
    /// </summary>
    public class PendingOrderInfo
    {
        public long RequestId { get; set; }
        public string OrderNo { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime CreateTime { get; set; }
        public string Status { get; set; }
    }

    /// <summary>
    /// 成交信息
    /// </summary>
    public class FilledOrderInfo
    {
        public string OrderNo { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime FillTime { get; set; }
    }

    #endregion

    #region 庫存與中台資料

    /// <summary>
    /// 庫存項目資料結構 (與TradingService共用)
    /// </summary>
    public class InventoryItem
    {
        public string StockId { get; set; }
        public string StockName { get; set; }
        public int CanSellQty { get; set; }
        public int CanBuyQty { get; set; }
        public decimal AvgCost { get; set; }
        public decimal MarketValue { get; set; }
        public string Market { get; set; }
    }

    #endregion

    #region 市場數據模型

    /// <summary>
    /// 監控股票資料 (用於即時行情更新)
    /// </summary>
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
        public long YesterdayVolume { get; set; }
        public decimal YesterdayClose { get; set; }
        public long EstimatedDailyVolume { get; set; }
        public decimal VolumeRatio => YesterdayVolume > 0 ? (decimal)Volume / YesterdayVolume : 0;
        public decimal EstimatedVolumeRatio => YesterdayVolume > 0 ? (decimal)EstimatedDailyVolume / YesterdayVolume : 0;
        public string EstimatedVolumeDisplay => EstimatedDailyVolume > 10000 ? $"{EstimatedDailyVolume / 10000.0:F1}萬" : EstimatedDailyVolume.ToString("N0");
        public string YesterdayVolumeDisplay => YesterdayVolume > 10000 ? $"{YesterdayVolume / 10000.0:F1}萬" : YesterdayVolume.ToString("N0");
    }

    /// <summary>
    /// Tick 資料
    /// </summary>
    public class TradeTick
    {
        public string Time { get; set; }
        public decimal Price { get; set; }
        public int Volume { get; set; }
        public System.Drawing.Color ForeColor { get; set; }
    }

    #endregion

    #region 策略介面

    /// <summary>
    /// 策略介面 - 使用正確的參數類型
    /// </summary>
    public interface ITradingStrategy
    {
        string Name { get; }
        event EventHandler<TradeSignal> OnSignalGenerated;
        void Initialize(decimal openPrice, decimal referencePrice);
        void ResetDailyState();

        /// <summary>
        /// Tick 事件處理 - 使用 PI31001 (逐筆成交)
        /// </summary>
        void OnTick(MonitoredStock stockData, PI31001 matchData);

        /// <summary>
        /// 深度行情更新 - 使用 PI31002 (五檔報價)
        /// </summary>
        void OnDepthUpdate(MonitoredStock stockData, PI31002 depthData);
    }

    /// <summary>
    /// 策略狀態 (用於 UI 顯示和策略管理)
    /// </summary>
    public class StrategyStatus
    {
        // UI 控制屬性
        public bool IsActive { get; set; }
        public string Status { get; set; } = "等待中";
        public string StrategyName { get; set; }

        // 股票資訊
        public string Symbol { get; set; }

        // 訊號追蹤
        public string LastSignal { get; set; } = "無";
        public int SignalCount { get; set; } = 0;
        public double AvgLatency { get; set; } = 0;

        // 策略配置
        public decimal CapitalAllocation { get; set; }
        public ShortSaleType ShortSaleType { get; set; }
        public TimeInForce EntryTimeInForce { get; set; }
        public bool ChasePartialFills { get; set; }
        public int MaxChaseAttempts { get; set; }

        // 顯示屬性
        public string CapitalAllocationDisplay => $"{CapitalAllocation:N0}";
        public string ShortSaleTypeDisplay => ShortSaleType == ShortSaleType.DayTradeShort ? "現股當沖" : "融券";
    }

    #endregion

    #region UI 輔助模型

    /// <summary>
    /// 交易訊號記錄 (用於UI顯示)
    /// </summary>
    public class TradeSignalRecord
    {
        public DateTime Time { get; set; }
        public string Symbol { get; set; }
        public TradeAction Action { get; set; }
        public string Reason { get; set; }
        public decimal Price { get; set; }
    }

    /// <summary>
    /// 系統日誌層級
    /// </summary>
    public enum SystemLogLevel
    {
        Debug, Info, Warning, Error
    }

    /// <summary>
    /// 系統日誌
    /// </summary>
    public class SystemLog
    {
        public DateTime Time { get; set; }
        public SystemLogLevel Level { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
    }

    #endregion
}