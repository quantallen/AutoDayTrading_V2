using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DayTradingSystem
{
    /// <summary>
    /// 自定義DataGridView列，用於繪製K棒圖
    /// </summary>
    public class CandlestickColumn : DataGridViewColumn
    {
        public CandlestickColumn() : base(new CandlestickCell())
        {
            this.ReadOnly = true;
            this.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        public override DataGridViewCell CellTemplate
        {
            get { return base.CellTemplate; }
            set
            {
                if (value != null && !value.GetType().IsAssignableFrom(typeof(CandlestickCell)))
                {
                    throw new InvalidCastException("Must be a CandlestickCell");
                }
                base.CellTemplate = value;
            }
        }
    }

    /// <summary>
    /// 自定義DataGridView單元格，用於繪製K棒圖
    /// </summary>
    public class CandlestickCell : DataGridViewCell
    {
        public CandlestickCell() : base()
        {
        }

        public override Type ValueType
        {
            get { return typeof(object); }
        }

        public override Type FormattedValueType
        {
            get { return typeof(string); }
        }

        protected override void Paint(Graphics graphics,
            Rectangle clipBounds,
            Rectangle cellBounds,
            int rowIndex,
            DataGridViewElementStates cellState,
            object value,
            object formattedValue,
            string errorText,
            DataGridViewCellStyle cellStyle,
            DataGridViewAdvancedBorderStyle advancedBorderStyle,
            DataGridViewPaintParts paintParts)
        {
            // [修正] 手動處理背景繪製，確保顏色與其他儲存格一致
            // 1. 判斷儲存格是否被選中
            bool isSelected = (cellState & DataGridViewElementStates.Selected) != 0;

            // 2. 根據是否選中，從傳入的 cellStyle 取得正確的背景色
            //    (這個 cellStyle 繼承自 DataGridView 的 DefaultCellStyle)
            Color backColor = isSelected ? cellStyle.SelectionBackColor : cellStyle.BackColor;

            // 3. 使用純色筆刷填滿整個儲存格的背景，這會覆蓋掉預設的黑色畫布
            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                graphics.FillRectangle(backBrush, cellBounds);
            }

            // --- 後續繪製 K棒的程式碼維持不變 ---
            if (rowIndex < 0 || DataGridView == null || rowIndex >= DataGridView.Rows.Count)
                return;

            try
            {
                var row = DataGridView.Rows[rowIndex];
                if (row == null || row.DataBoundItem == null)
                    return;

                var stock = row.DataBoundItem as MonitoredStock;
                if (stock != null)
                {
                    DrawCandlestick(graphics, cellBounds, stock);
                }
            }
            catch (Exception)
            {
                // 靜默處理異常
            }
        }

        private void DrawCandlestick(Graphics g, Rectangle bounds, MonitoredStock stock)
        {
            if (g == null || stock == null || bounds.Width <= 0 || bounds.Height <= 0)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padding = 8;
            int candleWidth = bounds.Width - padding * 2;
            int candleHeight = bounds.Height - padding * 2;

            if (candleWidth <= 0 || candleHeight <= 0)
                return;

            int centerX = bounds.X + bounds.Width / 2;

            // 如果沒有開盤價，使用當前價格繪製簡單指示器
            if (stock.OpenPrice == 0 || stock.HighPrice == 0 || stock.LowPrice == 0)
            {
                DrawSimpleIndicator(g, bounds, stock, centerX, padding);
                return;
            }

            // 計算價格範圍
            decimal open = stock.OpenPrice;
            decimal high = stock.HighPrice;
            decimal low = stock.LowPrice;
            decimal close = stock.Price;

            decimal priceRange = high - low;
            if (priceRange == 0) priceRange = 0.01m;

            // 計算各價位的Y座標
            Func<decimal, int> getY = (price) =>
            {
                float ratio = (float)((high - price) / priceRange);
                return bounds.Y + padding + (int)(ratio * candleHeight);
            };

            int yHigh = getY(high);
            int yLow = getY(low);
            int yOpen = getY(open);
            int yClose = getY(close);

            // 確定K棒類型和顏色
            bool isRedCandle = stock.IsRedCandle;
            Color candleColor = isRedCandle ? Color.FromArgb(220, 50, 50) : Color.FromArgb(50, 180, 50);

            // 繪製上影線
            int yTop = Math.Min(yOpen, yClose);
            if (yHigh < yTop)
            {
                using (Pen wickPen = new Pen(candleColor, 2))
                {
                    g.DrawLine(wickPen, centerX, yHigh, centerX, yTop);
                }
            }

            // 繪製下影線
            int yBottom = Math.Max(yOpen, yClose);
            if (yLow > yBottom)
            {
                using (Pen wickPen = new Pen(candleColor, 2))
                {
                    g.DrawLine(wickPen, centerX, yBottom, centerX, yLow);
                }
            }

            // 繪製實體
            int bodyTop = yTop;
            int bodyHeight = Math.Abs(yClose - yOpen);
            if (bodyHeight < 2) bodyHeight = 2;

            int bodyWidth = Math.Min(20, candleWidth);
            int bodyLeft = centerX - bodyWidth / 2;

            Rectangle candleRect = new Rectangle(bodyLeft, bodyTop, bodyWidth, bodyHeight);

            using (SolidBrush brush = new SolidBrush(candleColor))
            {
                g.FillRectangle(brush, candleRect);
            }
        }

        private void DrawSimpleIndicator(Graphics g, Rectangle bounds, MonitoredStock stock,
            int centerX, int padding)
        {
            int indicatorCenterY = bounds.Y + bounds.Height / 2;

            if (stock.Price == 0)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, 100, 100)))
                {
                    g.FillEllipse(brush, centerX - 3, indicatorCenterY - 3, 6, 6);
                }
                return;
            }

            Color indicatorColor;
            if (stock.ReferencePrice > 0)
            {
                indicatorColor = stock.Price >= stock.ReferencePrice
                    ? Color.FromArgb(220, 50, 50)
                    : Color.FromArgb(50, 180, 50);
            }
            else
            {
                indicatorColor = Color.FromArgb(200, 200, 50);
            }

            int indicatorSize = 10;

            using (SolidBrush brush = new SolidBrush(indicatorColor))
            {
                g.FillEllipse(brush,
                    centerX - indicatorSize / 2,
                    indicatorCenterY - indicatorSize / 2,
                    indicatorSize,
                    indicatorSize);
            }

            using (Pen pen = new Pen(Color.FromArgb(200, indicatorColor), 1.5f))
            {
                g.DrawEllipse(pen,
                    centerX - indicatorSize / 2,
                    indicatorCenterY - indicatorSize / 2,
                    indicatorSize,
                    indicatorSize);
            }

            if (bounds.Height > 35)
            {
                string priceText = $"{stock.Price:F2}";
                using (Font smallFont = new Font("Arial", 6.5f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(180, 180, 180)))
                {
                    SizeF textSize = g.MeasureString(priceText, smallFont);
                    float textX = centerX - textSize.Width / 2;
                    float textY = bounds.Y + bounds.Height - padding - textSize.Height - 2;
                    g.DrawString(priceText, smallFont, textBrush, textX, textY);
                }
            }
        }

        protected override object GetValue(int rowIndex)
        {
            return string.Empty;
        }

        protected override object GetFormattedValue(object value, int rowIndex,
            ref DataGridViewCellStyle cellStyle,
            System.ComponentModel.TypeConverter valueTypeConverter,
            System.ComponentModel.TypeConverter formattedValueTypeConverter,
            DataGridViewDataErrorContexts context)
        {
            return string.Empty;
        }

        public override object Clone()
        {
            CandlestickCell cell = (CandlestickCell)base.Clone();
            return cell;
        }
    }
}