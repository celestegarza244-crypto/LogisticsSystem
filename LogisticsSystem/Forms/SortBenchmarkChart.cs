using System.ComponentModel;
using System.Drawing.Drawing2D;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

/// <summary>
/// Gráfica log-log del tiempo (ms) contra n. Línea continua = medición; línea punteada = curva teórica
/// c·n·log n (QuickSort, MergeSort) o c·n² (InsertionSort) calibrada con el primer punto.
/// En escala log-log, una pendiente cercana a 1 indica O(n log n) y una cercana a 2 indica O(n²).
/// </summary>
[DesignerCategory("Code")]
public class SortBenchmarkChart : Panel
{
    private static readonly Color QuickColor = Color.FromArgb(67, 147, 195);
    private static readonly Color MergeColor = Color.FromArgb(244, 165, 56);
    private static readonly Color InsertionColor = Color.FromArgb(214, 96, 77);

    private SortBenchmarkResult[] _results = Array.Empty<SortBenchmarkResult>();

    /// <summary>Creates the chart with a white, double-buffered surface.</summary>
    public SortBenchmarkChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
    }

    /// <summary>Sets the measurements to draw and repaints the chart.</summary>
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

        using Font titleFont = new("Segoe UI", 9f, FontStyle.Bold);
        using Font smallFont = new("Segoe UI", 8f);
        g.DrawString("Tiempo de ordenamiento (ms) vs n, escala log-log", titleFont, Brushes.Black, 8, 6);

        if (_results.Length == 0)
        {
            if (DesignMode)
            {
                g.DrawLine(Pens.SteelBlue, 40, 200, 300, 90);
                g.DrawLine(Pens.IndianRed, 40, 190, 300, 40);
            }

            g.DrawString("Ejecuta la prueba para ver la gráfica.", smallFont, Brushes.Gray, 8, 40);
            return;
        }

        int left = 50;
        int top = 58;
        int right = ClientSize.Width - 14;
        int bottom = ClientSize.Height - 34;
        int plotWidth = right - left;
        int plotHeight = bottom - top;
        if (plotHeight < 40 || plotWidth < 60)
        {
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

        using Pen gridPen = new(Color.Gainsboro);
        for (double p = floorPower; p <= ceilPower; p++)
        {
            float y = YOf(Math.Pow(10, p));
            g.DrawLine(gridPen, left, y, right, y);
            g.DrawString(Math.Pow(10, p).ToString("G"), smallFont, Brushes.DimGray, 2, y - 7);
        }

        foreach (SortBenchmarkResult r in _results)
        {
            float x = XOf(r.Size);
            g.DrawLine(gridPen, x, top, x, bottom);
            g.DrawString(r.Size.ToString("N0"), smallFont, Brushes.Black, x - 22, bottom + 4);
        }

        g.DrawLine(Pens.Black, left, bottom, right, bottom);
        g.DrawLine(Pens.Black, left, top, left, bottom);

        DrawSeries(g, smallFont, "QuickSort", QuickColor, false, XOf, YOf, r => r.Quick.Milliseconds, 0);
        DrawSeries(g, smallFont, "MergeSort", MergeColor, false, XOf, YOf, r => r.Merge.Milliseconds, 1);
        DrawSeries(g, smallFont, "InsertionSort", InsertionColor, true, XOf, YOf,
            r => r.Insertion?.Milliseconds ?? double.NaN, 2);
    }

    private static double[] Values(SortBenchmarkResult r) =>
        new[] { r.Quick.Milliseconds, r.Merge.Milliseconds, r.Insertion?.Milliseconds ?? double.NaN };

    private void DrawSeries(Graphics g, Font font, string name, Color color, bool quadratic,
        Func<double, float> xOf, Func<double, float> yOf, Func<SortBenchmarkResult, double> value, int legendSlot)
    {
        PointF? previous = null;
        double baseN = 0;
        double baseMs = 0;
        bool any = false;
        using Pen line = new(color, 2.2f);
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

            g.FillEllipse(brush, point.X - 4, point.Y - 4, 8, 8);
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

        // Curva teórica calibrada con el primer punto: c·n·ln n o c·n².
        double k = quadratic ? baseMs / (baseN * baseN) : baseMs / (baseN * Math.Log(baseN));
        double lastN = _results[^1].Size;
        using Pen dashed = new(color, 1.2f) { DashStyle = DashStyle.Dash };
        PointF? last = null;
        for (int i = 0; i <= 20; i++)
        {
            double n = baseN * Math.Pow(lastN / baseN, i / 20.0);
            double ms = quadratic ? k * n * n : k * n * Math.Log(n);
            PointF p = new(xOf(n), yOf(ms));
            if (last.HasValue)
            {
                g.DrawLine(dashed, last.Value, p);
            }

            last = p;
        }

        int legendX = 58 + legendSlot * 118;
        g.FillRectangle(brush, legendX, 30, 10, 10);
        g.DrawString(name, font, Brushes.Black, legendX + 13, 27);
    }
}
