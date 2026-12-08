using System.ComponentModel;
using System.Drawing.Drawing2D;
using LogisticsSystem.Models;

namespace LogisticsSystem.Forms;

/// <summary>
/// Dibuja la red logística (nodos en círculo, caminos con su distancia) y resalta en rojo la ruta óptima calculada.
/// Los caminos de doble sentido se dibujan como una línea; los de un solo sentido llevan flecha.
/// </summary>
[DesignerCategory("Code")]
public class NetworkMapPanel : Panel
{
    private const float NodeRadius = 17f;
    private const int TitleHeight = 26;
    private const int LegendHeight = 24;

    private static readonly Color WarehouseColor = Color.FromArgb(67, 147, 195);
    private static readonly Color CenterColor = Color.FromArgb(244, 165, 80);
    private static readonly Color AddressColor = Color.FromArgb(90, 174, 97);
    private static readonly Color RouteColor = Color.FromArgb(200, 40, 40);

    private readonly ToolTip _tip = new();
    private DistributionNode[] _nodes = Array.Empty<DistributionNode>();
    private RouteResult[] _routes = Array.Empty<RouteResult>();
    private int _hoverIndex = -1;

    /// <summary>Creates the panel with a white, double-buffered surface.</summary>
    public NetworkMapPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
    }

    /// <summary>Asigna la red a dibujar y, opcionalmente, la ruta a resaltar.</summary>
    public void SetData(DistributionNode[] nodes, RouteResult? route)
    {
        _nodes = nodes;
        _routes = route is null ? Array.Empty<RouteResult>() : new[] { route };
        _hoverIndex = -1;
        Invalidate();
    }

    /// <summary>Asigna la red a dibujar y todos los tramos de una ruta de reparto (almacén, paradas y regreso) para resaltarlos.</summary>
    public void SetPlan(DistributionNode[] nodes, RouteResult[] segments)
    {
        _nodes = nodes;
        _routes = (RouteResult[])segments.Clone();
        _hoverIndex = -1;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tip.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int hit = FindNodeAt(e.Location);
        if (hit == _hoverIndex)
        {
            return;
        }

        _hoverIndex = hit;
        if (hit < 0)
        {
            _tip.Hide(this);
            return;
        }

        DistributionNode node = _nodes[hit];
        string zone = node.ZipCode.Length == 0 ? string.Empty : $"\nC.P. {node.ZipCode}";
        _tip.Show($"{node.Code} - {node.Name}\n{TypeText(node.Type)}{zone}", this, e.X + 14, e.Y + 14);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverIndex = -1;
        _tip.Hide(this);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new("Segoe UI", 9f, FontStyle.Bold);
        using Font smallFont = new("Segoe UI", 8f);
        g.DrawString("Mapa de la red logística (distancias en km)", titleFont, Brushes.Black, 8, 6);

        if (_nodes.Length == 0)
        {
            g.DrawString("La red no tiene nodos.", smallFont, Brushes.Gray, 8, 40);
            return;
        }

        PointF[] points = ComputePositions();
        DrawEdges(g, points, smallFont, highlighted: false);
        DrawEdges(g, points, smallFont, highlighted: true);
        DrawNodes(g, points);
        DrawLegend(g, smallFont);
    }

    private PointF[] ComputePositions()
    {
        int n = _nodes.Length;
        PointF[] points = new PointF[n];
        float cx = ClientSize.Width / 2f;
        float cy = (TitleHeight + ClientSize.Height - LegendHeight) / 2f;
        if (n == 1)
        {
            points[0] = new PointF(cx, cy);
            return points;
        }

        float radius = Math.Min(ClientSize.Width / 2f, (ClientSize.Height - TitleHeight - LegendHeight) / 2f) - NodeRadius - 14f;
        if (radius < 20f)
        {
            radius = 20f;
        }

        for (int i = 0; i < n; i++)
        {
            double angle = -Math.PI / 2 + 2 * Math.PI * i / n;
            points[i] = new PointF(cx + radius * (float)Math.Cos(angle), cy + radius * (float)Math.Sin(angle));
        }

        return points;
    }

    private int FindNodeAt(Point location)
    {
        if (_nodes.Length == 0)
        {
            return -1;
        }

        PointF[] points = ComputePositions();
        for (int i = 0; i < points.Length; i++)
        {
            float dx = location.X - points[i].X;
            float dy = location.Y - points[i].Y;
            if (dx * dx + dy * dy <= NodeRadius * NodeRadius)
            {
                return i;
            }
        }

        return -1;
    }

    private bool IsRouteEdge(int a, int b)
    {
        foreach (RouteResult route in _routes)
        {
            if (!route.Found)
            {
                continue;
            }

            DistributionNode[] path = route.Path;
            for (int i = 0; i < path.Length - 1; i++)
            {
                int from = path[i].Index;
                int to = path[i + 1].Index;
                if ((from == a && to == b) || (from == b && to == a))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool OnRoute(int nodeIndex)
    {
        foreach (RouteResult route in _routes)
        {
            if (route.Found && route.PathContains(nodeIndex))
            {
                return true;
            }
        }

        return false;
    }

    private void DrawEdges(Graphics g, PointF[] points, Font labelFont, bool highlighted)
    {
        using Pen pen = highlighted
            ? new Pen(RouteColor, 3.5f)
            : new Pen(Color.FromArgb(150, 150, 150), 1.5f);

        foreach (DistributionNode node in _nodes)
        {
            for (RoadEdge? edge = node.FirstEdge; edge is not null; edge = edge.Next)
            {
                DistributionNode target = edge.Target;
                bool twoWay = target.HasEdgeTo(node);
                if (twoWay && node.Index > target.Index)
                {
                    continue; // the pair is drawn once, from the lower index
                }

                if (IsRouteEdge(node.Index, target.Index) != highlighted)
                {
                    continue;
                }

                PointF from = points[node.Index];
                PointF to = points[target.Index];
                if (!twoWay)
                {
                    to = Shorten(from, to, NodeRadius + 2f);
                    pen.EndCap = LineCap.ArrowAnchor;
                }
                else
                {
                    pen.EndCap = LineCap.Flat;
                }

                g.DrawLine(pen, from, to);
                DrawDistanceLabel(g, labelFont, from, to, edge.DistanceKm, highlighted);
            }
        }
    }

    private static PointF Shorten(PointF from, PointF to, float amount)
    {
        float dx = to.X - from.X;
        float dy = to.Y - from.Y;
        float length = (float)Math.Sqrt(dx * dx + dy * dy);
        if (length < 1f)
        {
            return to;
        }

        return new PointF(to.X - dx / length * amount, to.Y - dy / length * amount);
    }

    private static void DrawDistanceLabel(Graphics g, Font font, PointF from, PointF to, double km, bool highlighted)
    {
        string text = km.ToString("0.##");
        SizeF size = g.MeasureString(text, font);
        float x = (from.X + to.X) / 2f - size.Width / 2f;
        float y = (from.Y + to.Y) / 2f - size.Height / 2f;
        g.FillRectangle(Brushes.White, x, y, size.Width, size.Height);
        using Brush brush = new SolidBrush(highlighted ? RouteColor : Color.FromArgb(70, 70, 70));
        g.DrawString(text, font, brush, x, y);
    }

    private void DrawNodes(Graphics g, PointF[] points)
    {
        using Font codeFont = new("Segoe UI", 7.5f, FontStyle.Bold);
        using StringFormat center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        foreach (DistributionNode node in _nodes)
        {
            PointF p = points[node.Index];
            RectangleF box = new(p.X - NodeRadius, p.Y - NodeRadius, NodeRadius * 2, NodeRadius * 2);
            using Brush fill = new SolidBrush(NodeColor(node.Type));
            g.FillEllipse(fill, box);

            Color outline = Color.FromArgb(60, 60, 60);
            float width = 1.5f;
            if (OnRoute(node.Index))
            {
                outline = RouteColor;
                width = 3f;
                if (node.Index == _routes[0].Origin.Index)
                {
                    outline = Color.FromArgb(0, 110, 40);
                }
            }

            using Pen border = new(outline, width);
            g.DrawEllipse(border, box);
            g.DrawString(node.Code, codeFont, Brushes.Black, box, center);
        }
    }

    private void DrawLegend(Graphics g, Font font)
    {
        float y = ClientSize.Height - LegendHeight + 6;
        float x = 8;
        x = DrawLegendDot(g, font, WarehouseColor, "Almacén central", x, y);
        x = DrawLegendDot(g, font, CenterColor, "Centro de acopio", x, y);
        x = DrawLegendDot(g, font, AddressColor, "Domicilio", x, y);
        using Pen routePen = new(RouteColor, 3f);
        g.DrawLine(routePen, x, y + 7, x + 22, y + 7);
        g.DrawString("Ruta", font, Brushes.Black, x + 26, y);
    }

    private static float DrawLegendDot(Graphics g, Font font, Color color, string text, float x, float y)
    {
        using Brush brush = new SolidBrush(color);
        g.FillEllipse(brush, x, y + 1, 12, 12);
        g.DrawEllipse(Pens.DimGray, x, y + 1, 12, 12);
        g.DrawString(text, font, Brushes.Black, x + 16, y);
        return x + 16 + g.MeasureString(text, font).Width + 8;
    }

    private static Color NodeColor(NodeType type) => type switch
    {
        NodeType.CentralWarehouse => WarehouseColor,
        NodeType.CollectionCenter => CenterColor,
        _ => AddressColor
    };

    private static string TypeText(NodeType type) => type switch
    {
        NodeType.CentralWarehouse => "Almacén central",
        NodeType.CollectionCenter => "Centro de acopio",
        _ => "Domicilio de entrega"
    };
}
