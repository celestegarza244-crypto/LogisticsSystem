using System.ComponentModel;
using System.Drawing.Drawing2D;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

/// <summary>
/// Gráfica log-log del tiempo (ms) contra n para QuickSort, MergeSort y HeapSort.
/// </summary>
[DesignerCategory("Code")]
public class SortBenchmarkChart : Panel
{
    private static readonly Color QuickColor = Color.FromArgb(37, 99, 235);
    private static readonly Color MergeColor = Color.FromArgb(245, 158, 11);
    private static readonly Color HeapColor = Color.FromArgb(16, 185, 129);

    private SortBenchmarkResult[] _results = Array.Empty<SortBenchmarkResult>();

    public SortBenchmarkChart()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(250, 252, 255);
        BorderStyle = BorderStyle.FixedSingle;
        ResizeRedraw = true;
    }

    public void SetResults(SortBenchmarkResult[] results)
    {
        _results = results;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new("Segoe UI", 9.5f, FontStyle.Bold);
        using Font smallFont = new("Segoe UI", 8f);
        using Brush titleBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
        g.DrawString("Tiempo de ordenamiento (ms) vs n, escala log-log", titleFont, titleBrush, 10, 8);

        int left = 54;
        int top = 52;
        int right = Math.Max(left + 80, ClientSize.Width - 14);
        int bottom = Math.Max(top + 60, ClientSize.Height - 32);
        int plotWidth = right - left;
        int plotHeight = bottom - top;

        using Brush plotBg = new SolidBrush(Color.White);
        g.FillRectangle(plotBg, left, top, plotWidth, plotHeight);
        g.DrawRectangle(Pens.LightGray, left, top, plotWidth, plotHeight);

        DrawLegendHeader(g, smallFont, right);

        if (_results.Length == 0)
        {
            using StringFormat center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Pulsa «Ejecutar prueba» para ver las curvas O(n log n).", smallFont, Brushes.Gray,
                new RectangleF(left + 12, top + 12, plotWidth - 24, plotHeight - 24), center);
            return;
        }

        double minN = _results[0].Size;
        double maxN = _results[^1].Size;
        double minMs = double.MaxValue;
        double maxMs = double.MinValue;
        foreach (SortBenchmarkResult r in _results)
        {
            foreach (double v in Values(r))
            {
                if (double.IsNaN(v))
                {
                    continue;
                }

                double safe = Math.Max(v, 0.001);
                minMs = Math.Min(minMs, safe);
                maxMs = Math.Max(maxMs, safe);
            }
        }

        double floorPower = Math.Floor(Math.Log10(minMs));
        double ceilPower = Math.Ceiling(Math.Log10(maxMs));
        if (ceilPower <= floorPower)
        {
            ceilPower = floorPower + 1;
        }

        double xLow = Math.Log10(minN) - 0.08;
        double xHigh = Math.Log10(maxN) + 0.08;

        float XOf(double n) => (float)(left + (Math.Log10(n) - xLow) / (xHigh - xLow) * plotWidth);
        float YOf(double ms)
        {
            double ratio = (Math.Log10(Math.Max(ms, 0.001)) - floorPower) / (ceilPower - floorPower);
            return (float)(bottom - ratio * plotHeight);
        }

        using Pen gridPen = new(Color.FromArgb(226, 232, 240));
        for (double p = floorPower; p <= ceilPower; p++)
        {
            float y = YOf(Math.Pow(10, p));
            g.DrawLine(gridPen, left, y, right, y);
            g.DrawString(Math.Pow(10, p).ToString("G"), smallFont, Brushes.DimGray, 4, y - 7);
        }

        foreach (SortBenchmarkResult r in _results)
        {
            float x = XOf(r.Size);
            g.DrawLine(gridPen, x, top, x, bottom);
            string label = r.Size.ToString("N0");
            SizeF lblSize = g.MeasureString(label, smallFont);
            g.DrawString(label, smallFont, Brushes.Black, x - lblSize.Width / 2f, bottom + 6);
        }

        g.DrawLine(Pens.Black, left, bottom, right, bottom);
        g.DrawLine(Pens.Black, left, top, left, bottom);

        DrawSeries(g, QuickColor, XOf, YOf, r => r.Quick.Milliseconds);
        DrawSeries(g, MergeColor, XOf, YOf, r => r.Merge.Milliseconds);
        DrawSeries(g, HeapColor, XOf, YOf, r => r.Heap?.Milliseconds ?? double.NaN);
    }

    private static void DrawLegendHeader(Graphics g, Font font, int right)
    {
        string[] names = { "QuickSort", "MergeSort", "HeapSort" };
        Color[] colors = { QuickColor, MergeColor, HeapColor };
        float x = 12f;
        for (int i = 0; i < 3; i++)
        {
            using SolidBrush brush = new(colors[i]);
            g.FillRectangle(brush, x, 31, 10, 10);
            g.DrawString(names[i], font, Brushes.Black, x + 13, 28);
            x += 13 + g.MeasureString(names[i], font).Width + 14;
            if (x > right - 50)
            {
                break;
            }
        }
    }

    private static double[] Values(SortBenchmarkResult r) =>
        new[] { r.Quick.Milliseconds, r.Merge.Milliseconds, r.Heap?.Milliseconds ?? double.NaN };

    private void DrawSeries(Graphics g, Color color,
        Func<double, float> xOf, Func<double, float> yOf, Func<SortBenchmarkResult, double> value)
    {
        PointF? previous = null;
        double baseN = 0;
        double baseMs = 0;
        bool any = false;
        using Pen line = new(color, 2.4f);
        using SolidBrush brush = new(color);

        foreach (SortBenchmarkResult r in _results)
        {
            double ms = value(r);
            if (double.IsNaN(ms))
            {
                continue;
            }

            PointF point = new(xOf(r.Size), yOf(ms));
            if (previous.HasValue)
            {
                g.DrawLine(line, previous.Value, point);
            }

            g.FillEllipse(brush, point.X - 4.5f, point.Y - 4.5f, 9f, 9f);
            previous = point;
            if (!any)
            {
                baseN = r.Size;
                baseMs = Math.Max(ms, 0.001);
                any = true;
            }
        }

        if (!any)
        {
            return;
        }

        double k = baseMs / (baseN * Math.Log(baseN));
        double lastN = _results[^1].Size;
        using Pen dashed = new(color, 1.2f) { DashStyle = DashStyle.Dash };
        PointF? last = null;
        for (int i = 0; i <= 20; i++)
        {
            double n = baseN * Math.Pow(lastN / baseN, i / 20.0);
            double ms = k * n * Math.Log(n);
            PointF p = new(xOf(n), yOf(ms));
            if (last.HasValue)
            {
                g.DrawLine(dashed, last.Value, p);
            }

            last = p;
        }
    }
}
