using System.Drawing.Drawing2D;
using System.ComponentModel;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

/// <summary>Gráfica de barras agrupadas (escala logarítmica) del tiempo promedio por búsqueda.</summary>
[DesignerCategory("Code")]
public class BenchmarkChart : Panel
{
    private static readonly Color SequentialColor = Color.FromArgb(214, 96, 77);
    private static readonly Color BstColor = Color.FromArgb(67, 147, 195);
    private static readonly Color HashColor = Color.FromArgb(90, 174, 97);

    private SearchBenchmarkResult[] _results = Array.Empty<SearchBenchmarkResult>();

    /// <summary>Creates the chart with a white, double-buffered surface.</summary>
    public BenchmarkChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
    }

    /// <summary>Sets the measurements to draw and repaints the chart.</summary>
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

        using Font titleFont = new("Segoe UI", 9f, FontStyle.Bold);
        using Font smallFont = new("Segoe UI", 8f);
        g.DrawString("Tiempo promedio por búsqueda (microsegundos, escala log)", titleFont, Brushes.Black, 8, 6);

        if (_results.Length == 0)
        {
            if (DesignMode)
            {
                g.FillRectangle(Brushes.LightSteelBlue, 40, 70, 50, 120);
                g.FillRectangle(Brushes.IndianRed, 100, 100, 50, 90);
                g.FillRectangle(Brushes.SeaGreen, 160, 150, 50, 40);
            }

            g.DrawString("Ejecuta la prueba para ver la gráfica.", smallFont, Brushes.Gray, 8, 40);
            return;
        }

        int left = 58;
        int top = 48;
        int right = ClientSize.Width - 12;
        int bottom = ClientSize.Height - 34;
        int plotHeight = bottom - top;
        int plotWidth = right - left;
        if (plotHeight < 40 || plotWidth < 60)
        {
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

        using Pen gridPen = new(Color.Gainsboro);
        for (double p = floorPower; p <= ceilPower; p++)
        {
            float y = YOf(Math.Pow(10, p));
            g.DrawLine(gridPen, left, y, right, y);
            g.DrawString(Math.Pow(10, p).ToString("G"), smallFont, Brushes.DimGray, 4, y - 7);
        }

        g.DrawLine(Pens.Black, left, bottom, right, bottom);
        g.DrawLine(Pens.Black, left, top, left, bottom);

        float groupWidth = (float)plotWidth / _results.Length;
        float barWidth = groupWidth * 0.22f;
        for (int i = 0; i < _results.Length; i++)
        {
            SearchBenchmarkResult r = _results[i];
            float groupLeft = left + i * groupWidth + groupWidth * 0.12f;
            double[] values = { r.SequentialMicros, r.BstMicros, r.HashMicros };
            Color[] colors = { SequentialColor, BstColor, HashColor };
            for (int k = 0; k < 3; k++)
            {
                float x = groupLeft + k * (barWidth + 3);
                float y = YOf(values[k]);
                using SolidBrush brush = new(colors[k]);
                g.FillRectangle(brush, x, y, barWidth, bottom - y);
                g.DrawString(values[k].ToString("0.##"), smallFont, Brushes.Black, x - 2, y - 14);
            }

            g.DrawString($"n = {r.Size:N0}", smallFont, Brushes.Black, groupLeft, bottom + 4);
        }

        int legendX = right - 250;
        string[] names = { "Secuencial", "ABB", "Hash" };
        Color[] legendColors = { SequentialColor, BstColor, HashColor };
        for (int k = 0; k < 3; k++)
        {
            using SolidBrush brush = new(legendColors[k]);
            g.FillRectangle(brush, legendX + k * 82, 28, 10, 10);
            g.DrawString(names[k], smallFont, Brushes.Black, legendX + k * 82 + 13, 25);
        }
    }
}
