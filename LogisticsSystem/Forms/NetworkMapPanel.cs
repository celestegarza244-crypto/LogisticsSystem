using System.ComponentModel;
using System.Drawing.Drawing2D;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Forms;

[DesignerCategory("Code")]
public class NetworkMapPanel : Panel
{
    private const float NodeRadius = 15f;
    private const int TitleHeight = 26;
    private const int LegendHeight = 24;

    private static readonly Color WarehouseColor = Color.FromArgb(59, 130, 246);
    private static readonly Color CenterColor = Color.FromArgb(245, 158, 11);
    private static readonly Color AddressColor = Color.FromArgb(16, 185, 129);
    private static readonly Color RouteColor = Color.FromArgb(220, 38, 38);
    private static readonly Color BlockedColor = Color.FromArgb(234, 88, 12);
    private static readonly Color DepotHighlightColor = Color.FromArgb(21, 128, 61);

    private readonly ToolTip _tip = new();
    private DistributionNode[] _nodes = Array.Empty<DistributionNode>();
    private RouteResult[] _routes = Array.Empty<RouteResult>();
    private DeliveryStop[] _stops = Array.Empty<DeliveryStop>();
    private PointF[]? _customPoints;
    private Size _lastLayoutSize;
    private int _depotIndex = -1;
    private int _hoverIndex = -1;
    private int _dragIndex = -1;

    public NetworkMapPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(250, 252, 255);
        BorderStyle = BorderStyle.FixedSingle;
    }

    public void SetData(DistributionNode[] nodes, RouteResult? route)
    {
        bool sameNodes = ReferenceEquals(_nodes, nodes) || _nodes.Length == nodes.Length;
        _nodes = nodes;
        _routes = route is null ? Array.Empty<RouteResult>() : new[] { route };
        _stops = Array.Empty<DeliveryStop>();
        _depotIndex = route is { Found: true } ? route.Origin.Index : -1;
        _hoverIndex = -1;
        if (!sameNodes)
        {
            _customPoints = null;
        }

        Invalidate();
    }

    public void SetPlan(DistributionNode[] nodes, DeliveryPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        bool sameNodes = ReferenceEquals(_nodes, nodes) || _nodes.Length == nodes.Length;
        _nodes = nodes;
        _routes = (RouteResult[])plan.Segments.Clone();
        _stops = (DeliveryStop[])plan.Stops.Clone();
        _depotIndex = plan.HasRoute ? plan.Depot.Index : -1;
        _hoverIndex = -1;
        if (!sameNodes)
        {
            _customPoints = null;
        }

        Invalidate();
    }

    public void SetPlan(DistributionNode[] nodes, RouteResult[] segments)
    {
        bool sameNodes = ReferenceEquals(_nodes, nodes) || _nodes.Length == nodes.Length;
        _nodes = nodes;
        _routes = (RouteResult[])segments.Clone();
        _stops = Array.Empty<DeliveryStop>();
        _depotIndex = segments.Length > 0 && segments[0].Found ? segments[0].Origin.Index : -1;
        _hoverIndex = -1;
        if (!sameNodes)
        {
            _customPoints = null;
        }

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

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || _nodes.Length == 0)
        {
            return;
        }

        int hit = FindNodeAt(e.Location);
        if (hit >= 0)
        {
            if (_customPoints is null || _customPoints.Length != _nodes.Length)
            {
                _customPoints = ComputeDefaultPositions();
                _lastLayoutSize = ClientSize;
            }

            _dragIndex = hit;
            _tip.Hide(this);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _dragIndex = -1;
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        _customPoints = null;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_dragIndex >= 0 && _customPoints is not null && _dragIndex < _customPoints.Length)
        {
            float minX = NodeRadius + 14f;
            float maxX = Math.Max(minX + 10f, ClientSize.Width - NodeRadius - 14f);
            float minY = TitleHeight + NodeRadius + 8f;
            float maxY = Math.Max(minY + 10f, ClientSize.Height - LegendHeight - NodeRadius - 14f);
            float x = Math.Clamp(e.X, minX, maxX);
            float y = Math.Clamp(e.Y, minY, maxY);
            _customPoints[_dragIndex] = new PointF(x, y);
            Invalidate();
            return;
        }

        int hit = FindNodeAt(e.Location);
        if (hit == _hoverIndex)
        {
            return;
        }

        _hoverIndex = hit;
        Invalidate();
        if (hit < 0)
        {
            _tip.Hide(this);
            return;
        }

        DistributionNode node = _nodes[hit];
        string zone = node.ZipCode.Length == 0 ? string.Empty : $"C.P. {node.ZipCode}";
        string stopInfo = GetStopOrderText(hit);
        _tip.Show($"{node.Code} - {node.Name}{TypeText(node.Type)}{zone}{stopInfo}", this, e.X + 14, e.Y + 14);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverIndex = -1;
        _dragIndex = -1;
        _tip.Hide(this);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using Font titleFont = new("Segoe UI", 9f, FontStyle.Bold);
        using Font smallFont = new("Segoe UI", 7.5f);
        using Brush titleBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
        g.DrawString("Red logística (distancias en km)", titleFont, titleBrush, 10, 6);

        if (_nodes.Length == 0)
        {
            g.DrawString("La red no tiene nodos.", smallFont, Brushes.Gray, 10, 40);
            return;
        }

        PointF[] points = GetPositions();
        if (_customPoints is null)
        {
            DrawRadialGuides(g);
        }

        DynamicArray<RectangleF> occupied = BuildNodeObstacles(points);
        DrawEdges(g, points, smallFont, highlighted: false, occupied);
        DrawEdges(g, points, smallFont, highlighted: true, occupied);
        DrawNodes(g, points);
        DrawLegend(g, smallFont);
    }

    private PointF[] GetPositions()
    {
        if (_customPoints is not null && _customPoints.Length == _nodes.Length && _lastLayoutSize == ClientSize)
        {
            return _customPoints;
        }

        _customPoints = null;
        return ComputeDefaultPositions();
    }

    private PointF[] ComputeDefaultPositions()
    {
        int n = _nodes.Length;
        PointF[] points = new PointF[n];
        float cx = ClientSize.Width / 2f;
        float cy = (TitleHeight + ClientSize.Height - LegendHeight) / 2f - 4f;

        if (n == 1)
        {
            points[0] = new PointF(cx, cy);
            return points;
        }

        int[] warehouses = CollectByType(NodeType.CentralWarehouse);
        int[] centers = CollectByType(NodeType.CollectionCenter);
        int[] addresses = CollectByType(NodeType.DeliveryAddress);

        float maxRx = Math.Max(55f, ClientSize.Width / 2f - NodeRadius - 26f);
        float maxRy = Math.Max(50f, (ClientSize.Height - TitleHeight - LegendHeight) / 2f - NodeRadius - 18f);

        if (warehouses.Length == 0)
        {
            PlaceEllipseRing(points, CollectAllIndices(), cx, cy, maxRx * 0.90f, maxRy * 0.90f, -Math.PI / 2);
            return points;
        }

        if (warehouses.Length == 1)
        {
            points[warehouses[0]] = new PointF(cx, cy);
        }
        else
        {
            PlaceEllipseRing(points, warehouses, cx, cy, Math.Min(46f, maxRx * 0.25f), Math.Min(36f, maxRy * 0.25f), -Math.PI / 2);
        }

        if (centers.Length > 0 && addresses.Length > 0)
        {
            double[] nodeAngles = new double[n];
            double centerStart = centers.Length == 2 ? Math.PI : -Math.PI * 0.75;
            for (int k = 0; k < centers.Length; k++)
            {
                double angle = centerStart + 2.0 * Math.PI * k / centers.Length;
                nodeAngles[centers[k]] = angle;
                points[centers[k]] = new PointF(
                    cx + maxRx * 0.50f * (float)Math.Cos(angle),
                    cy + maxRy * 0.52f * (float)Math.Sin(angle));
            }

            PlaceConnectedAddresses(points, addresses, nodeAngles, cx, cy, maxRx * 0.95f, maxRy * 0.93f);
        }
        else if (centers.Length > 0)
        {
            PlaceEllipseRing(points, centers, cx, cy, maxRx * 0.88f, maxRy * 0.88f, -Math.PI / 2);
        }
        else if (addresses.Length > 0)
        {
            PlaceEllipseRing(points, addresses, cx, cy, maxRx * 0.90f, maxRy * 0.90f, -Math.PI / 2);
        }

        return points;
    }

    private void PlaceConnectedAddresses(PointF[] points, int[] addresses, double[] nodeAngles, float cx, float cy, float rx, float ry)
    {
        int count = addresses.Length;
        double[] desired = new double[count];

        for (int k = 0; k < count; k++)
        {
            int addrIdx = addresses[k];
            double sumX = 0;
            double sumY = 0;
            int links = 0;

            foreach (DistributionNode other in _nodes)
            {
                if (other.Type != NodeType.CollectionCenter)
                {
                    continue;
                }

                if (_nodes[addrIdx].HasEdgeTo(other) || other.HasEdgeTo(_nodes[addrIdx]))
                {
                    sumX += Math.Cos(nodeAngles[other.Index]);
                    sumY += Math.Sin(nodeAngles[other.Index]);
                    links++;
                }
            }

            desired[k] = links > 0
                ? Math.Atan2(sumY, sumX)
                : -Math.PI / 2 + 2.0 * Math.PI * k / count;
        }

        int[] order = new int[count];
        for (int i = 0; i < count; i++)
        {
            order[i] = i;
        }

        Array.Sort(order, (a, b) => desired[a].CompareTo(desired[b]));

        double minGap = Math.Min(0.85, (2.0 * Math.PI) / Math.Max(count + 1, 4));
        double[] placed = new double[count];
        for (int i = 0; i < count; i++)
        {
            placed[i] = desired[order[i]];
        }

        for (int pass = 0; pass < 4; pass++)
        {
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                double diff = NormalizePositiveAngle(placed[next] - placed[i]);
                if (diff < minGap)
                {
                    double push = (minGap - diff) * 0.5;
                    placed[i] -= push;
                    placed[next] += push;
                }
            }
        }

        for (int i = 0; i < count; i++)
        {
            int addrIdx = addresses[order[i]];
            double angle = placed[i];
            points[addrIdx] = new PointF(
                cx + rx * (float)Math.Cos(angle),
                cy + ry * (float)Math.Sin(angle));
        }
    }

    private static double NormalizePositiveAngle(double angle)
    {
        double twoPi = 2.0 * Math.PI;
        angle %= twoPi;
        return angle < 0 ? angle + twoPi : angle;
    }

    private static DynamicArray<RectangleF> BuildNodeObstacles(PointF[] points)
    {
        DynamicArray<RectangleF> list = new(Math.Max(points.Length, 4));
        float pad = NodeRadius + 5f;
        for (int i = 0; i < points.Length; i++)
        {
            list.Add(new RectangleF(points[i].X - pad, points[i].Y - pad, pad * 2f, pad * 2f + 10f));
        }

        return list;
    }

    private int[] CollectAllIndices()
    {
        int[] all = new int[_nodes.Length];
        for (int i = 0; i < all.Length; i++)
        {
            all[i] = i;
        }

        return all;
    }

    private int[] CollectByType(NodeType type)
    {
        DynamicArray<int> list = new();
        for (int i = 0; i < _nodes.Length; i++)
        {
            if (_nodes[i].Type == type)
            {
                list.Add(i);
            }
        }

        return list.ToArray();
    }

    private static void PlaceEllipseRing(PointF[] points, int[] indices, float cx, float cy, float rx, float ry, double startAngle)
    {
        int count = indices.Length;
        if (count == 0)
        {
            return;
        }

        for (int k = 0; k < count; k++)
        {
            double angle = startAngle + 2.0 * Math.PI * k / count;
            points[indices[k]] = new PointF(
                cx + rx * (float)Math.Cos(angle),
                cy + ry * (float)Math.Sin(angle));
        }
    }

    private void DrawRadialGuides(Graphics g)
    {
        int warehouses = CollectByType(NodeType.CentralWarehouse).Length;
        int centers = CollectByType(NodeType.CollectionCenter).Length;
        int addresses = CollectByType(NodeType.DeliveryAddress).Length;
        if (warehouses == 0 || (centers == 0 && addresses == 0))
        {
            return;
        }

        float cx = ClientSize.Width / 2f;
        float cy = (TitleHeight + ClientSize.Height - LegendHeight) / 2f - 4f;
        float maxRx = Math.Max(55f, ClientSize.Width / 2f - NodeRadius - 26f);
        float maxRy = Math.Max(50f, (ClientSize.Height - TitleHeight - LegendHeight) / 2f - NodeRadius - 18f);

        using Pen ringPen = new(Color.FromArgb(226, 232, 240), 1f) { DashStyle = DashStyle.Dot };
        if (centers > 0 && addresses > 0)
        {
            float rx1 = maxRx * 0.50f;
            float ry1 = maxRy * 0.52f;
            g.DrawEllipse(ringPen, cx - rx1, cy - ry1, rx1 * 2f, ry1 * 2f);

            float rx2 = maxRx * 0.95f;
            float ry2 = maxRy * 0.93f;
            g.DrawEllipse(ringPen, cx - rx2, cy - ry2, rx2 * 2f, ry2 * 2f);
        }
        else
        {
            float rx = maxRx * 0.88f;
            float ry = maxRy * 0.88f;
            g.DrawEllipse(ringPen, cx - rx, cy - ry, rx * 2f, ry * 2f);
        }
    }

    private int FindNodeAt(Point location)
    {
        if (_nodes.Length == 0)
        {
            return -1;
        }

        PointF[] points = GetPositions();
        for (int i = 0; i < points.Length; i++)
        {
            float dx = location.X - points[i].X;
            float dy = location.Y - points[i].Y;
            if (dx * dx + dy * dy <= (NodeRadius + 3f) * (NodeRadius + 3f))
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

    private void DrawEdges(Graphics g, PointF[] points, Font labelFont, bool highlighted, DynamicArray<RectangleF> occupied)
    {
        using Pen pen = highlighted
            ? new Pen(RouteColor, 3.2f)
            : new Pen(Color.FromArgb(180, 192, 206), 1.4f);
        using Pen blockedPen = new(BlockedColor, 2.2f) { DashStyle = DashStyle.Dash };

        foreach (DistributionNode node in _nodes)
        {
            for (RoadEdge? edge = node.FirstEdge; edge is not null; edge = edge.Next)
            {
                DistributionNode target = edge.Target;
                RoadEdge? reverse = target.FindEdgeTo(node);
                bool twoWay = reverse is not null;
                if (twoWay && node.Index > target.Index)
                {
                    continue;
                }

                if (IsRouteEdge(node.Index, target.Index) != highlighted)
                {
                    continue;
                }

                bool blocked = !highlighted && (edge.IsBlocked || (reverse is not null && reverse.IsBlocked));
                Pen activePen = blocked ? blockedPen : pen;

                PointF from = points[node.Index];
                PointF to = points[target.Index];
                if (!twoWay)
                {
                    to = Shorten(from, to, NodeRadius + 3f);
                    activePen.EndCap = LineCap.ArrowAnchor;
                }
                else
                {
                    activePen.EndCap = LineCap.Flat;
                }

                g.DrawLine(activePen, from, to);
                DrawDistanceLabel(g, labelFont, from, to, edge.DistanceKm, highlighted, blocked, node.Index, target.Index, occupied);
            }
        }

        if (highlighted)
        {
            DrawRouteArrows(g, points);
        }
    }

    private void DrawRouteArrows(Graphics g, PointF[] points)
    {
        using Brush arrowBrush = new SolidBrush(RouteColor);
        foreach (RouteResult route in _routes)
        {
            if (!route.Found || route.Path.Length < 2)
            {
                continue;
            }

            for (int i = 0; i < route.Path.Length - 1; i++)
            {
                PointF a = points[route.Path[i].Index];
                PointF b = points[route.Path[i + 1].Index];
                float dx = b.X - a.X;
                float dy = b.Y - a.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len < NodeRadius * 2.4f)
                {
                    continue;
                }

                float ux = dx / len;
                float uy = dy / len;
                float tipX = a.X + dx * 0.72f;
                float tipY = a.Y + dy * 0.72f;
                const float arrowLen = 7.5f;
                const float arrowHalfW = 4.2f;
                PointF p1 = new(tipX, tipY);
                PointF p2 = new(tipX - ux * arrowLen - uy * arrowHalfW, tipY - uy * arrowLen + ux * arrowHalfW);
                PointF p3 = new(tipX - ux * arrowLen + uy * arrowHalfW, tipY - uy * arrowLen - ux * arrowHalfW);
                g.FillPolygon(arrowBrush, new[] { p1, p2, p3 });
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

    private void DrawDistanceLabel(Graphics g, Font font, PointF from, PointF to, double km, bool highlighted, bool blocked, int idxA, int idxB, DynamicArray<RectangleF> occupied)
    {
        string text = blocked ? $"✕ {km:0.##}" : km.ToString("0.##");
        SizeF size = g.MeasureString(text, font);
        float padX = 3.5f;
        float padY = 0.5f;
        float w = size.Width + padX * 2f;
        float h = size.Height + padY * 2f;

        float dx = to.X - from.X;
        float dy = to.Y - from.Y;
        float len = (float)Math.Sqrt(dx * dx + dy * dy);
        float nx = len > 1f ? -dy / len : 0f;
        float ny = len > 1f ? dx / len : 0f;
        float preferredSide = ((idxA * 3 + idxB) % 2 == 0) ? 1f : -1f;

        float[] tCandidates = { 0.48f, 0.36f, 0.60f, 0.28f, 0.68f };
        float[] sideCandidates = { 8f * preferredSide, -8f * preferredSide, 16f * preferredSide, -16f * preferredSide, 0f };

        RectangleF chosen = RectangleF.Empty;
        bool foundFree = false;

        for (int s = 0; s < sideCandidates.Length && !foundFree; s++)
        {
            for (int ti = 0; ti < tCandidates.Length; ti++)
            {
                float cx = from.X + dx * tCandidates[ti] + nx * sideCandidates[s];
                float cy = from.Y + dy * tCandidates[ti] + ny * sideCandidates[s];
                float rx = Math.Clamp(cx - w / 2f, 4f, Math.Max(4f, ClientSize.Width - w - 4f));
                float ry = Math.Clamp(cy - h / 2f, TitleHeight + 2f, Math.Max(TitleHeight + 2f, ClientSize.Height - LegendHeight - h - 2f));
                RectangleF candidate = new(rx, ry, w, h);

                if (!OverlapsAny(candidate, occupied))
                {
                    chosen = candidate;
                    foundFree = true;
                    break;
                }
            }
        }

        if (!foundFree)
        {
            float cx = from.X + dx * 0.48f + nx * 10f * preferredSide;
            float cy = from.Y + dy * 0.48f + ny * 10f * preferredSide;
            chosen = new RectangleF(cx - w / 2f, cy - h / 2f, w, h);
        }

        occupied.Add(RectangleF.Inflate(chosen, 2f, 2f));

        Color bgColor = highlighted
            ? Color.FromArgb(254, 242, 242)
            : (blocked ? Color.FromArgb(255, 247, 237) : Color.White);
        Color borderColor = highlighted
            ? Color.FromArgb(248, 113, 113)
            : (blocked ? Color.FromArgb(251, 146, 60) : Color.FromArgb(203, 213, 225));
        Color fgColor = highlighted
            ? Color.FromArgb(185, 28, 28)
            : (blocked ? Color.FromArgb(194, 65, 12) : Color.FromArgb(71, 85, 105));

        using Brush bg = new SolidBrush(bgColor);
        using Pen border = new(borderColor, 1f);
        g.FillRectangle(bg, chosen);
        g.DrawRectangle(border, chosen.X, chosen.Y, chosen.Width, chosen.Height);

        using Brush textBrush = new SolidBrush(fgColor);
        g.DrawString(text, font, textBrush, chosen.X + padX, chosen.Y + padY);
    }

    private static bool OverlapsAny(RectangleF rect, DynamicArray<RectangleF> occupied)
    {
        for (int i = 0; i < occupied.Count; i++)
        {
            if (rect.IntersectsWith(occupied[i]))
            {
                return true;
            }
        }

        return false;
    }

    private void DrawNodes(Graphics g, PointF[] points)
    {
        using Font codeFont = new("Segoe UI", 7f, FontStyle.Bold);
        using Font badgeFont = new("Segoe UI", 6.5f, FontStyle.Bold);
        using Font nameFont = new("Segoe UI", 6.8f);
        using Brush labelBrush = new SolidBrush(Color.FromArgb(51, 65, 85));
        using StringFormat center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        foreach (DistributionNode node in _nodes)
        {
            PointF p = points[node.Index];
            if (node.Index == _hoverIndex)
            {
                RectangleF halo = new(p.X - NodeRadius - 4f, p.Y - NodeRadius - 4f, (NodeRadius + 4f) * 2, (NodeRadius + 4f) * 2);
                using Brush haloBrush = new SolidBrush(Color.FromArgb(55, 59, 130, 246));
                g.FillEllipse(haloBrush, halo);
            }

            if (node.Type == NodeType.CentralWarehouse)
            {
                RectangleF outer = new(p.X - NodeRadius - 3f, p.Y - NodeRadius - 3f, (NodeRadius + 3f) * 2, (NodeRadius + 3f) * 2);
                using Pen hubPen = new(Color.FromArgb(147, 197, 253), 2f);
                g.DrawEllipse(hubPen, outer);
            }

            RectangleF box = new(p.X - NodeRadius, p.Y - NodeRadius, NodeRadius * 2, NodeRadius * 2);
            using Brush fill = new SolidBrush(NodeColor(node.Type));
            g.FillEllipse(fill, box);

            Color outline = Color.FromArgb(51, 65, 85);
            float width = 1.6f;
            if (OnRoute(node.Index))
            {
                outline = node.Index == _depotIndex ? DepotHighlightColor : RouteColor;
                width = 3f;
            }

            using Pen border = new(outline, width);
            g.DrawEllipse(border, box);
            g.DrawString(node.Code, codeFont, Brushes.White, box, center);

            string shortLabel = ShortName(node.Name);
            SizeF lblSize = g.MeasureString(shortLabel, nameFont);
            g.DrawString(shortLabel, nameFont, labelBrush, p.X - lblSize.Width / 2f, p.Y + NodeRadius + 1f);

            string stopNumbers = GetStopBadgeText(node.Index);
            if (stopNumbers.Length > 0)
            {
                float badgeW = Math.Max(14f, stopNumbers.Length * 6f + 6f);
                RectangleF badge = new(p.X + NodeRadius - 5f, p.Y - NodeRadius - 5f, badgeW, 14f);
                using Brush badgeBg = new SolidBrush(Color.FromArgb(15, 23, 42));
                g.FillEllipse(badgeBg, badge);
                g.DrawEllipse(Pens.White, badge);
                g.DrawString(stopNumbers, badgeFont, Brushes.White, badge, center);
            }
        }
    }

    private string GetStopBadgeText(int nodeIndex)
    {
        if (_stops.Length == 0)
        {
            return string.Empty;
        }

        DynamicArray<string> nums = new();
        for (int i = 0; i < _stops.Length; i++)
        {
            if (_stops[i].Node.Index == nodeIndex)
            {
                nums.Add((i + 1).ToString());
            }
        }

        return nums.Count == 0 ? string.Empty : string.Join(",", nums.ToArray());
    }

    private string GetStopOrderText(int nodeIndex)
    {
        string badge = GetStopBadgeText(nodeIndex);
        return badge.Length == 0 ? string.Empty : $"Parada de entrega #{badge}";
    }

    private static string ShortName(string name)
    {
        if (name.StartsWith("Entrega - ", StringComparison.OrdinalIgnoreCase))
        {
            return name.Substring("Entrega - ".Length);
        }

        if (name.StartsWith("Centro de Acopio ", StringComparison.OrdinalIgnoreCase))
        {
            return "Acopio " + name.Substring("Centro de Acopio ".Length);
        }

        if (name.StartsWith("Almacén Central ", StringComparison.OrdinalIgnoreCase))
        {
            return "Almacén " + name.Substring("Almacén Central ".Length);
        }

        return name.Length > 18 ? name.Substring(0, 16) + "…" : name;
    }

    private void DrawLegend(Graphics g, Font font)
    {
        float y = ClientSize.Height - LegendHeight + 5;
        float x = 8;
        x = DrawLegendDot(g, font, WarehouseColor, "Almacén", x, y);
        x = DrawLegendDot(g, font, CenterColor, "Acopio", x, y);
        x = DrawLegendDot(g, font, AddressColor, "Domicilio", x, y);
        using Pen routePen = new(RouteColor, 3f);
        g.DrawLine(routePen, x, y + 6, x + 18, y + 6);
        g.DrawString("Ruta", font, Brushes.Black, x + 22, y);
        x += 22 + g.MeasureString("Ruta", font).Width + 8;
        using Pen blockedPen = new(BlockedColor, 2.2f) { DashStyle = DashStyle.Dash };
        g.DrawLine(blockedPen, x, y + 6, x + 18, y + 6);
        g.DrawString("Bloqueada", font, Brushes.Black, x + 22, y);
    }

    private static float DrawLegendDot(Graphics g, Font font, Color color, string text, float x, float y)
    {
        using Brush brush = new SolidBrush(color);
        g.FillEllipse(brush, x, y + 1, 10, 10);
        g.DrawEllipse(Pens.DimGray, x, y + 1, 10, 10);
        g.DrawString(text, font, Brushes.Black, x + 13, y);
        return x + 13 + g.MeasureString(text, font).Width + 6;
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
