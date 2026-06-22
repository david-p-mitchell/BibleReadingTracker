using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Bible_Reading_Tracker
{
    public class RangeSlider : Control
    {
        public RangeSlider()
        {
            DoubleBuffered = true;

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Minimum { get; set; } = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Maximum { get; set; } = 100;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int LowerValue { get; set; } = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int UpperValue { get; set; } = 30;

        public event EventHandler RangeChanged;

        private bool draggingLower;
        private bool draggingUpper;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;

            int lowerX = ValueToX(LowerValue);
            int upperX = ValueToX(UpperValue);

            g.FillRectangle(Brushes.LightGray, 0, Height / 2 - 4, Width, 8);

            g.FillRectangle(Brushes.DodgerBlue,
                Math.Min(lowerX, upperX),
                Height / 2 - 4,
                Math.Abs(upperX - lowerX),
                8);

            g.FillEllipse(Brushes.White, lowerX - 6, Height / 2 - 10, 12, 20);
            g.FillEllipse(Brushes.White, upperX - 6, Height / 2 - 10, 12, 20);

            g.DrawEllipse(Pens.Black, lowerX - 6, Height / 2 - 10, 12, 20);
            g.DrawEllipse(Pens.Black, upperX - 6, Height / 2 - 10, 12, 20);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int lowerDist = Math.Abs(e.X - ValueToX(LowerValue));
            int upperDist = Math.Abs(e.X - ValueToX(UpperValue));

            draggingLower = lowerDist < upperDist && lowerDist < 10;
            draggingUpper = upperDist <= lowerDist && upperDist < 10;

            Capture = draggingLower || draggingUpper;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!draggingLower && !draggingUpper) return;

            int value = XToValue(e.X);

            int prevLower = LowerValue;
            int prevUpper = UpperValue;

            if (draggingLower)
                LowerValue = Math.Min(value, UpperValue);

            if (draggingUpper)
                UpperValue = Math.Max(value, LowerValue);

            if (LowerValue != prevLower || UpperValue != prevUpper)
            {
                Invalidate();
                RangeChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            draggingLower = false;
            draggingUpper = false;
            Capture = false;
        }

        private int XToValue(int x)
        {
            int range = Maximum - Minimum;
            if (range <= 0) return Minimum;

            int padding = 8;
            int usableWidth = Math.Max(1, Width - (padding * 2));

            x = Math.Max(0, Math.Min(usableWidth, x - padding));

            float ratio = (float)x / usableWidth;

            return Minimum + (int)(ratio * range);
        }

        private int ValueToX(int value)
        {
            int range = Maximum - Minimum;
            if (range <= 0) return 0;

            int padding = 8;
            int usableWidth = Math.Max(1, Width - (padding * 2));

            value = Math.Max(Minimum, Math.Min(Maximum, value));

            float ratio = (float)(value - Minimum) / range;

            return padding + (int)(ratio * usableWidth);
        }
    }
}