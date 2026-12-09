using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private void SwitchDispatchPolicy()
    {
        if (_dispatch is null)
        {
            return;
        }

        DispatchPriorityMode mode = _cmbDispatchPolicy.SelectedIndex == 1
            ? DispatchPriorityMode.ExpressThenFifo
            : DispatchPriorityMode.ExpressThenLargestFirst;

        _dispatch.SetPriorityMode(mode);
        RefreshDispatch();
        SetStatus(mode == DispatchPriorityMode.ExpressThenLargestFirst
            ? "Política activa: Express primero, luego mayor volumen y peso."
            : "Política activa: Express primero, luego orden de llegada (FIFO).");
    }

    private void DispatchNext()
    {
        DispatchResult result = _dispatch.DispatchNext();
        RefreshAll();
        if (result.Outcome != DispatchOutcome.Dispatched)
        {
            SetStatus(result.Message);
            MessageBox.Show(this, result.Message, "Despacho", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SetStatus($"{result.Message} Destino: {DestinationText(result.Order!)}. " +
                  $"Ve a «Rutas y Mapa» y elige {result.Vehicle!.Plate} para ver su ruta de reparto.");
    }

    private void CancelSelected()
    {
        if (_lvQueue.SelectedItems.Count == 0 || _lvQueue.SelectedItems[0].Tag is not Order order)
        {
            throw new InvalidOperationException("Primero selecciona un pedido de la cola de prioridad.");
        }

        _dispatch.Cancel(order);
        RefreshAll();
        SetStatus($"Pedido {order.Id} cancelado.");
    }

    private void UndoLast()
    {
        AuditEntry entry = _dispatch.Undo();
        RefreshAll();
        SetStatus($"Operación #{entry.Id} revertida: {entry.Description}");
    }

    private void MarkDelivered()
    {
        if (_lvDispatched.SelectedItems.Count == 0 || _lvDispatched.SelectedItems[0].Tag is not Order order)
        {
            throw new InvalidOperationException("Primero selecciona un pedido asignado.");
        }

        _dispatch.MarkDelivered(order);
        RefreshAll();
        SetStatus($"Pedido {order.Id} marcado como entregado.");
    }

    private void RefreshDispatch()
    {
        Order[] queue = _dispatch.GetQueueSnapshot();
        ListViewItem[] queueRows = new ListViewItem[queue.Length];
        for (int i = 0; i < queue.Length; i++)
        {
            Order o = queue[i];
            ListViewItem row = Ui.Row(o, (i + 1).ToString(), o.Id, o.Customer.Name, ServiceText(o.Service),
                o.PackageCount.ToString(), o.TotalWeightKg.ToString("0.##"), o.TotalVolumeM3.ToString("0.###"), DestinationText(o));
            if (o.Service == ServiceType.Express)
            {
                row.BackColor = Color.FromArgb(255, 241, 204);
            }

            queueRows[i] = row;
        }

        Ui.Fill(_lvQueue, queueRows);
        _lblQueueInfo.Text = $"{queue.Length} pedido(s) en espera. Siguiente: " +
                             (queue.Length > 0 ? queue[0].ToString() : "ninguno");

        Vehicle[] vehicles = _fleet.ToArray();
        ListViewItem[] fleetRows = new ListViewItem[vehicles.Length];
        int assignedCount = 0;
        for (int i = 0; i < vehicles.Length; i++)
        {
            Vehicle v = vehicles[i];
            fleetRows[i] = Ui.Row(v, v.Plate, v.Description, v.CapacityKg.ToString("0.##"),
                v.AvailableKg.ToString("0.##"), v.CapacityM3.ToString("0.##"), v.AvailableM3.ToString("0.###"),
                v.AssignedOrderCount.ToString());
            assignedCount += v.AssignedOrderCount;
        }

        Ui.Fill(_lvFleet, fleetRows);

        ListViewItem[] assignedRows = new ListViewItem[assignedCount];
        int index = 0;
        foreach (Vehicle vehicle in vehicles)
        {
            foreach (Order o in vehicle.GetAssignedOrders())
            {
                assignedRows[index] = Ui.Row(o, o.Id, vehicle.Plate, o.Customer.Name, o.TotalWeightKg.ToString("0.##"),
                    ServiceText(o.Service), o.Status.ToString(), DestinationText(o));
                index++;
            }
        }

        Ui.Fill(_lvDispatched, assignedRows);

        AuditEntry[] history = _dispatch.Audit.GetHistoryNewestFirst();
        ListViewItem[] auditRows = new ListViewItem[history.Length];
        for (int i = 0; i < history.Length; i++)
        {
            AuditEntry a = history[i];
            auditRows[i] = Ui.Row(a, a.Id.ToString(), a.Timestamp.ToString("HH:mm:ss"), a.Type.ToString(),
                a.Order.Id, a.Description);
        }

        Ui.Fill(_lvAudit, auditRows);
        _lblAuditInfo.Text = history.Length == 0
            ? "La pila de auditoría está vacía."
            : $"{history.Length} operación(es) se pueden revertir. Tope de la pila: #{history[0].Id} ({history[0].Type}).";
    }
}
