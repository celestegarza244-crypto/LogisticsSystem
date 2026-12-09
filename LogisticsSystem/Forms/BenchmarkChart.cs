using System.ComponentModel;
using System.Drawing.Drawing2D;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

/// <summary>Gráfica de barras agrupadas (escala logarítmica) del tiempo promedio por búsqueda.</summary>
[DesignerCategory("Code")]
public class BenchmarkChart : Panel
{
    private static readonly Color SequentialColor = Color.FromArgb(220, 38, 38);
    private static readonly Color BstColor = Color.FromArgb(37, 99, 235);
    private static readonly Color HashColor = Color.FromArgb(16, 185, 129);

    private SearchBenchmarkResult[] _results = Array.Empty<SearchBenchmarkResult>();

    public BenchmarkChart()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(250, 252, 255);
        BorderStyle = BorderStyle.FixedSingle;
        ResizeRedraw = true;
    }

    public void SetResults(SearchBenchmarkResult[] results)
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
        g.DrawString("Tiempo promedio por búsqueda (µs, escala log)", titleFont, titleBrush, 10, 8);

        int left = 54;
        int top = 52;
        int right = Math.Max(left + 80, ClientSize.Width - 14);
        int bottom = Math.Max(top + 60, ClientSize.Height - 32);
        int plotHeight = bottom - top;
        int plotWidth = right - left;

        using Brush plotBg = new SolidBrush(Color.White);
        g.FillRectangle(plotBg, left, top, plotWidth, plotHeight);
        g.DrawRectangle(Pens.LightGray, left, top, plotWidth, plotHeight);

        DrawLegend(g, smallFont, right);

        if (_results.Length == 0)
        {
            using StringFormat center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Pulsa «Ejecutar prueba» para generar la gráfica comparativa.", smallFont, Brushes.Gray,
                new RectangleF(left + 12, top + 12, plotWidth - 24, plotHeight - 24), center);
            return;
        }

        double min = double.MaxValue;
        double max = double.MinValue;
        foreach (SearchBenchmarkResult r in _results)
        {
            foreach (double v in new[] { r.SequentialMicros, r.BstMicros, r.HashMicros })
            {
                double safe = Math.Max(v, 0.001);
                min = Math.Min(min, safe);
                max = Math.Max(max, safe);
            }
        }

        double floorPower = Math.Floor(Math.Log10(min));
        double ceilPower = Math.Ceiling(Math.Log10(max));
        if (ceilPower <= floorPower)
        {
            ceilPower = floorPower + 1;
        }

        float YOf(double value)
        {
            double safe = Math.Max(value, 0.001);
            double ratio = (Math.Log10(safe) - floorPower) / (ceilPower - floorPower);
            return (float)(bottom - ratio * plotHeight);
        }

        using Pen gridPen = new(Color.FromArgb(226, 232, 240));
        for (double p = floorPower; p <= ceilPower; p++)
        {
            float y = YOf(Math.Pow(10, p));
            g.DrawLine(gridPen, left, y, right, y);
            g.DrawString(Math.Pow(10, p).ToString("G"), smallFont, Brushes.DimGray, 4, y - 7);
        }

        g.DrawLine(Pens.Black, left, bottom, right, bottom);
        g.DrawLine(Pens.Black, left, top, left, bottom);

        float groupWidth = (float)plotWidth / _results.Length;
        float barWidth = Math.Max(8f, Math.Min(34f, groupWidth * 0.22f));
        for (int i = 0; i < _results.Length; i++)
        {
            SearchBenchmarkResult r = _results[i];
            float totalBarsWidth = barWidth * 3 + 6;
            float groupLeft = left + i * groupWidth + (groupWidth - totalBarsWidth) / 2f;
            double[] values = { r.SequentialMicros, r.BstMicros, r.HashMicros };
            Color[] colors = { SequentialColor, BstColor, HashColor };
            for (int k = 0; k < 3; k++)
            {
                float x = groupLeft + k * (barWidth + 3);
                float y = YOf(values[k]);
                using SolidBrush brush = new(colors[k]);
                g.FillRectangle(brush, x, y, barWidth, Math.Max(2f, bottom - y));
                g.DrawString(values[k].ToString("0.##"), smallFont, Brushes.Black, x - 2, Math.Max(top + 2, y - 14));
            }

            string label = $"n = {r.Size:N0}";
            SizeF lblSize = g.MeasureString(label, smallFont);
            g.DrawString(label, smallFont, Brushes.Black, left + i * groupWidth + (groupWidth - lblSize.Width) / 2f, bottom + 6);
        }
    }

    private static void DrawLegend(Graphics g, Font font, int right)
    {
        string[] names = { "Secuencial O(n)", "ABB O(log n)", "Hash O(1)" };
        Color[] legendColors = { SequentialColor, BstColor, HashColor };
        float x = 12f;
        for (int k = 0; k < 3; k++)
        {
            using SolidBrush brush = new(legendColors[k]);
            g.FillRectangle(brush, x, 31, 10, 10);
            g.DrawString(names[k], font, Brushes.Black, x + 13, 28);
            x += 13 + g.MeasureString(names[k], font).Width + 14;
            if (x > right - 60)
            {
                break;
            }
        }
    }
}
