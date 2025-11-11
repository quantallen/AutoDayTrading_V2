// BatchOrderManager.cs - 完整修正版
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DayTradingSystem
{
    /// <summary>
    /// 批量订单管理器 - 处理分批挂单、停损、停利
    /// 修正:
    /// 1. 支持设定开盘价往上几趴以内平均挂单
    /// 2. 涨幅不超过9%的硬性限制
    /// 3. 正确计算可用张数和价格级距
    /// </summary>
    public class BatchOrderManager
    {
        private readonly string _symbol;
        private readonly EnhancedStrategyConfig _config;
        private readonly TradingService _tradingService;
        private TheoreticalPosition _theoreticalPosition;
        private Dictionary<long, PendingOrderInfo> _activeBatchOrders = new Dictionary<long, PendingOrderInfo>();
        private bool _isStopLossTriggered = false;
        private bool _isExitInProgress = false;
        private CancellationTokenSource _batchExitCts;

        public event Action<string> OnLog;
        public event Action<TradeSignal> OnSignalGenerated;

        /// <summary>
        /// 理论部位
        /// </summary>
        public TheoreticalPosition TheoreticalPosition => _theoreticalPosition;

        /// <summary>
        /// 是否有活跃的挂单
        /// </summary>
        public bool HasActiveBatchOrders => _activeBatchOrders.Count > 0;

        public BatchOrderManager(string symbol, EnhancedStrategyConfig config, TradingService tradingService)
        {
            _symbol = symbol;
            _config = config;
            _tradingService = tradingService;
            _theoreticalPosition = new TheoreticalPosition { Symbol = symbol };
        }

        /// <summary>
        /// 执行分批挂单进场
        /// </summary>
        public void ExecuteBatchEntry(MonitoredStock stockData)
        {
            if (!_config.BatchEntry.Enabled)
            {
                Log("分批挂单未启用");
                return;
            }

            if (_activeBatchOrders.Count > 0)
            {
                Log("已有活跃挂单，跳过重复挂单");
                return;
            }

            decimal referencePrice = stockData.ReferencePrice;
            if (referencePrice <= 0)
            {
                Log("无效的昨收价，无法计算挂单价格");
                return;
            }

            // 计算每个价格级距和对应数量
            var orderLevels = CalculateOrderLevels(referencePrice, stockData.Price);

            if (orderLevels.Count == 0)
            {
                Log("无法计算有效的挂单级距");
                return;
            }

            Log($"准备分批挂单: 共 {orderLevels.Count} 个价格级距, 总张数 {orderLevels.Sum(l => l.Quantity) / 1000} 张");

            foreach (var level in orderLevels)
            {
                var signal = new TradeSignal
                {
                    Symbol = _symbol,
                    Action = TradeAction.OpenShort,
                    Price = level.Price,
                    Volume = level.Quantity,
                    Reason = $"分批挂单 @ {level.Price:F2} (涨幅{level.RisePercent:F2}%)",
                    Time = DateTime.Now
                };

                // 发送信号给主程序处理
                OnSignalGenerated?.Invoke(signal);

                // 记录到理论部位
                _theoreticalPosition.TheoreticalQty += level.Quantity;
            }

            Log($"分批挂单完成: 理论部位 {_theoreticalPosition.TheoreticalQty} 股 ({_theoreticalPosition.TheoreticalQty / 1000} 张)");
        }

        /// <summary>
        /// 计算分批挂单的价格级距
        /// 修正: 
        /// 1. 支持设定最高涨幅百分比 (MaxRisePercent)
        /// 2. 硬性限制不超过9%
        /// 3. 平均分配挂单数量到各个价格级距
        /// </summary>
        private List<OrderLevel> CalculateOrderLevels(decimal referencePrice, decimal currentPrice)
        {
            var levels = new List<OrderLevel>();

            // 基本参数
            decimal stepPercent = _config.BatchEntry.PriceStepPercent / 100m;
            int lotsPerStep = _config.BatchEntry.LotsPerStep;

            // 计算最大涨幅 (取用户设定和9%的最小值)
            decimal maxRisePercent = Math.Min(_config.BatchEntry.MaxRisePercent / 100m, 0.09m);

            // 计算可以挂单的级距数量
            int maxLevels = (int)Math.Floor(maxRisePercent / stepPercent) + 1;

            // 计算总资金可以支持多少张
            decimal avgPriceEstimate = referencePrice * (1 + maxRisePercent / 2m); // 估算平均价格
            int maxLotsFromCapital = (int)((_config.CapitalAllocation / avgPriceEstimate) / 1000m);

            // 取配置的最大张数和资金可支持张数的最小值
            int totalLotsToPlace = Math.Min(_config.BatchEntry.MaxTotalLots, maxLotsFromCapital);

            if (totalLotsToPlace <= 0)
            {
                Log($"资金不足，无法挂单。可用资金: {_config.CapitalAllocation:N0}, 估算平均价: {avgPriceEstimate:F2}");
                return levels;
            }

            // 计算实际使用的级距数量 (不超过总张数和最大级距)
            int actualLevels = Math.Min(maxLevels, (totalLotsToPlace + lotsPerStep - 1) / lotsPerStep);

            Log($"挂单规划: 最高涨幅{maxRisePercent * 100:F2}%, 级距{stepPercent * 100:F2}%, " +
                $"共{actualLevels}个级距, 总{totalLotsToPlace}张");

            // 计算每个级距的挂单
            int remainingLots = totalLotsToPlace;
            decimal totalCapitalUsed = 0;

            for (int i = 0; i < actualLevels && remainingLots > 0; i++)
            {
                decimal risePercent = stepPercent * i;

                // 检查是否超过最大涨幅
                if (risePercent > maxRisePercent)
                {
                    Log($"级距 {i} 涨幅 {risePercent * 100:F2}% 超过最大涨幅 {maxRisePercent * 100:F2}%，停止挂单");
                    break;
                }

                decimal levelPrice = referencePrice * (1 + risePercent);

                // 四舍五入到小数点后2位 (台股)
                levelPrice = Math.Round(levelPrice, 2, MidpointRounding.AwayFromZero);

                // 计算这个级距的张数
                int lotsForThisLevel;
                if (i == actualLevels - 1)
                {
                    // 最后一级，挂剩余所有张数
                    lotsForThisLevel = remainingLots;
                }
                else
                {
                    // 每级固定张数
                    lotsForThisLevel = Math.Min(lotsPerStep, remainingLots);
                }

                int quantity = lotsForThisLevel * 1000;
                decimal requiredCapital = levelPrice * quantity;

                // 检查资金是否足够
                if (totalCapitalUsed + requiredCapital > _config.CapitalAllocation)
                {
                    // 计算可挂的最大张数
                    decimal remainingCapital = _config.CapitalAllocation - totalCapitalUsed;
                    int maxLotsThisLevel = (int)(remainingCapital / (levelPrice * 1000));

                    if (maxLotsThisLevel > 0)
                    {
                        lotsForThisLevel = maxLotsThisLevel;
                        quantity = lotsForThisLevel * 1000;
                        requiredCapital = levelPrice * quantity;
                        Log($"最后一级调整为 {lotsForThisLevel} 张以符合资金限制");
                    }
                    else
                    {
                        Log($"剩余资金 {remainingCapital:N0} 不足以挂单，停止");
                        break;
                    }
                }

                levels.Add(new OrderLevel
                {
                    Price = levelPrice,
                    Quantity = quantity,
                    RisePercent = risePercent * 100m
                });

                totalCapitalUsed += requiredCapital;
                remainingLots -= lotsForThisLevel;

                Log($"  级距 {i + 1}: 价格 {levelPrice:F2} (涨幅{risePercent * 100:F2}%), " +
                    $"数量 {lotsForThisLevel}张, 所需资金 {requiredCapital:N0}");
            }

            Log($"挂单计算完成: {levels.Count}个级距, 总张数 {levels.Sum(l => l.Quantity) / 1000}, " +
                $"总资金 {totalCapitalUsed:N0}");

            return levels;
        }

        /// <summary>
        /// 检查并执行自动删单
        /// </summary>
        public void CheckAutoCancel(TimeSpan currentTime)
        {
            if (!_config.BatchEntry.AutoCancelTime.HasValue)
                return;

            if (_activeBatchOrders.Count == 0)
                return;

            if (currentTime >= _config.BatchEntry.AutoCancelTime.Value)
            {
                Log($"触发自动删单时间 {_config.BatchEntry.AutoCancelTime.Value}");
                CancelAllPendingOrders("到达自动删单时间");
            }
        }

        /// <summary>
        /// 取消所有挂单
        /// </summary>
        public void CancelAllPendingOrders(string reason)
        {
            if (_activeBatchOrders.Count == 0)
            {
                Log("没有需要取消的挂单");
                return;
            }

            Log($"开始取消 {_activeBatchOrders.Count} 笔挂单: {reason}");

            foreach (var kvp in _activeBatchOrders.ToList())
            {
                var order = kvp.Value;
                if (!string.IsNullOrEmpty(order.OrderNo))
                {
                    try
                    {
                        bool success = _tradingService.CancelOrder(order.OrderNo);
                        if (success)
                        {
                            Log($"取消挂单成功: {order.OrderNo} @ {order.Price:F2}");
                        }
                        else
                        {
                            Log($"取消挂单失败: {order.OrderNo}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"取消挂单异常: {order.OrderNo} - {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// 检查停损条件
        /// </summary>
        public void CheckStopLoss(MonitoredStock stockData)
        {
            if (!_config.StopLoss.Enabled || _isStopLossTriggered)
                return;

            if (_theoreticalPosition.ConfirmedQty <= 0)
                return;

            decimal currentPrice = stockData.AskPrice > 0 ? stockData.AskPrice : stockData.Price;
            if (currentPrice <= 0)
                return;

            decimal avgEntryPrice = _theoreticalPosition.ActualAvgPrice;
            if (avgEntryPrice <= 0)
                return;

            // 计算损失百分比 (做空: 价格上涨是损失)
            decimal lossPercent = ((currentPrice - avgEntryPrice) / avgEntryPrice) * 100m;

            if (lossPercent >= _config.StopLoss.TriggerPercent)
            {
                _isStopLossTriggered = true;
                Log($"触发停损: 当前价 {currentPrice:F2}, 平均成本 {avgEntryPrice:F2}, 亏损 {lossPercent:F2}%");

                // 先取消所有挂单
                CancelAllPendingOrders("触发停损，取消所有挂单");

                // 发送平仓信号
                var signal = new TradeSignal
                {
                    Symbol = _symbol,
                    Action = TradeAction.CloseShort,
                    Price = _config.StopLoss.UseMarketOrder ? 0 : currentPrice,
                    Volume = _theoreticalPosition.ConfirmedQty,
                    Reason = $"停损 @ {currentPrice:F2} (亏损 {lossPercent:F2}%)",
                    Time = DateTime.Now
                };

                OnSignalGenerated?.Invoke(signal);
            }
        }

        /// <summary>
        /// 检查并执行分批停利
        /// </summary>
        public void CheckBatchExit(MonitoredStock stockData, TimeSpan currentTime)
        {
            if (!_config.BatchExit.Enabled || _isExitInProgress)
                return;

            if (_theoreticalPosition.ConfirmedQty <= 0)
                return;

            // 检查是否进入停利时间窗口
            if (currentTime < _config.BatchExit.StartTime || currentTime > _config.BatchExit.EndTime)
                return;

            // 如果设置了停利百分比，检查是否达到
            if (_config.BatchExit.TriggerPercent > 0)
            {
                decimal currentPrice = stockData.AskPrice > 0 ? stockData.AskPrice : stockData.Price;
                if (currentPrice <= 0)
                    return;

                decimal profitPercent = ((_theoreticalPosition.ActualAvgPrice - currentPrice) / _theoreticalPosition.ActualAvgPrice) * 100m;

                if (profitPercent < _config.BatchExit.TriggerPercent)
                {
                    return; // 未达到停利条件
                }
            }

            _isExitInProgress = true;
            Log($"开始分批停利: 总部位 {_theoreticalPosition.ConfirmedQty} 股, 分 {_config.BatchExit.BatchCount} 批");

            // 取消所有挂单
            CancelAllPendingOrders("开始分批停利");

            // 启动异步分批停利任务
            _batchExitCts = new CancellationTokenSource();
            Task.Run(() => ExecuteBatchExitAsync(stockData, _batchExitCts.Token));
        }

        /// <summary>
        /// 异步执行分批停利
        /// </summary>
        private async Task ExecuteBatchExitAsync(MonitoredStock stockData, CancellationToken ct)
        {
            try
            {
                int totalQty = _theoreticalPosition.ConfirmedQty;
                int batchCount = _config.BatchExit.BatchCount;
                int qtyPerBatch = totalQty / batchCount;
                int remainingQty = totalQty;

                for (int i = 0; i < batchCount && !ct.IsCancellationRequested; i++)
                {
                    int currentBatchQty = (i == batchCount - 1) ? remainingQty : qtyPerBatch;

                    if (currentBatchQty <= 0)
                        break;

                    decimal exitPrice = stockData.AskPrice > 0 ? stockData.AskPrice : stockData.Price;

                    var signal = new TradeSignal
                    {
                        Symbol = _symbol,
                        Action = TradeAction.CloseShort,
                        Price = exitPrice,
                        Volume = currentBatchQty,
                        Reason = $"分批停利 {i + 1}/{batchCount} @ {exitPrice:F2}",
                        Time = DateTime.Now
                    };

                    OnSignalGenerated?.Invoke(signal);
                    Log($"分批停利 {i + 1}/{batchCount}: {currentBatchQty} 股 @ {exitPrice:F2}");

                    remainingQty -= currentBatchQty;

                    // 如果不是最后一批，等待间隔时间
                    if (i < batchCount - 1)
                    {
                        await Task.Delay(_config.BatchExit.IntervalSeconds * 1000, ct);
                    }
                }

                Log("分批停利完成");
            }
            catch (TaskCanceledException)
            {
                Log("分批停利被取消");
            }
            catch (Exception ex)
            {
                Log($"分批停利执行错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新订单状态（由主程序调用）
        /// </summary>
        public void OnOrderUpdate(LiveOrder order)
        {
            // 更新挂单状态
            if (_activeBatchOrders.TryGetValue(order.RequestId, out var pendingOrder))
            {
                pendingOrder.OrderNo = order.OrderNo;
                pendingOrder.Status = order.Status.ToString();

                if (order.Status == LiveOrderStatus.FullyFilled || order.Status == LiveOrderStatus.Cancelled)
                {
                    _activeBatchOrders.Remove(order.RequestId);
                    Log($"挂单状态更新: RequestId={order.RequestId}, Status={order.Status}");
                }
            }

            // 更新成交信息
            if (order.TotalFilledQty > 0)
            {
                UpdateFilledQuantity(order);
            }
        }

        /// <summary>
        /// 更新已成交数量
        /// </summary>
        private void UpdateFilledQuantity(LiveOrder order)
        {
            // 查找对应的理论挂单
            var pendingOrder = _theoreticalPosition.PendingOrders
                .FirstOrDefault(o => o.RequestId == order.RequestId);

            if (pendingOrder != null)
            {
                // 更新状态
                pendingOrder.OrderNo = order.OrderNo;
                pendingOrder.Status = order.Status == LiveOrderStatus.FullyFilled ? "完全成交" :
                                     order.Status == LiveOrderStatus.PartiallyFilled ? "部分成交" :
                                     order.Status.ToString();
            }

            // 重新计算确认数量
            int previousConfirmed = _theoreticalPosition.ConfirmedQty;
            _theoreticalPosition.ConfirmedQty = _theoreticalPosition.FilledOrders.Sum(f => f.Quantity);

            // 更新平均价格
            if (_theoreticalPosition.FilledOrders.Count > 0)
            {
                decimal totalCost = _theoreticalPosition.FilledOrders.Sum(f => f.Price * f.Quantity);
                int totalQty = _theoreticalPosition.FilledOrders.Sum(f => f.Quantity);
                _theoreticalPosition.ActualAvgPrice = totalQty > 0 ? totalCost / totalQty : 0;
            }

            if (_theoreticalPosition.ConfirmedQty != previousConfirmed)
            {
                Log($"部位更新: 确认 {_theoreticalPosition.ConfirmedQty} 股 ({_theoreticalPosition.ConfirmedQty / 1000} 张), " +
                    $"平均价 {_theoreticalPosition.ActualAvgPrice:F2}");
            }
        }

        /// <summary>
        /// 记录成交信息
        /// </summary>
        public void OnDealReport(string orderNo, decimal price, int quantity, DateTime fillTime)
        {
            // 检查是否已经记录过这笔成交
            var existingFill = _theoreticalPosition.FilledOrders
                .FirstOrDefault(f => f.OrderNo == orderNo && f.FillTime == fillTime && f.Quantity == quantity);

            if (existingFill != null)
            {
                // 已经记录过，不重复记录
                return;
            }

            _theoreticalPosition.FilledOrders.Add(new FilledOrderInfo
            {
                OrderNo = orderNo,
                Price = price,
                Quantity = quantity,
                FillTime = fillTime
            });

            Log($"成交记录: {orderNo} @ {price:F2}, {quantity}股 ({quantity / 1000}张)");

            // 更新部位信息
            UpdateFilledQuantity(null);
        }

        /// <summary>
        /// 添加挂单到追踪列表
        /// </summary>
        public void AddPendingOrder(long requestId, string orderNo, decimal price, int quantity)
        {
            var pendingOrder = new PendingOrderInfo
            {
                RequestId = requestId,
                OrderNo = orderNo,
                Price = price,
                Quantity = quantity,
                CreateTime = DateTime.Now,
                Status = "已送出"
            };

            _activeBatchOrders[requestId] = pendingOrder;
            _theoreticalPosition.PendingOrders.Add(pendingOrder);
        }

        /// <summary>
        /// 重置状态
        /// </summary>
        public void Reset()
        {
            _activeBatchOrders.Clear();
            _theoreticalPosition = new TheoreticalPosition { Symbol = _symbol };
            _isStopLossTriggered = false;
            _isExitInProgress = false;
            _batchExitCts?.Cancel();
            Log("批量管理器已重置");
        }

        private void Log(string message)
        {
            OnLog?.Invoke($"[批量-{_symbol}] {message}");
        }

        /// <summary>
        /// 订单级距
        /// </summary>
        private class OrderLevel
        {
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public decimal RisePercent { get; set; }
        }
    }
}