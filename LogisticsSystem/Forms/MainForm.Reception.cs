using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;

namespace LogisticsSystem.Forms;

public partial class MainForm
{
    private readonly DynamicArray<PackageDraft> _drafts = new();

    private bool _refreshingCustomers;

    private void RegisterCustomer()
    {
        if (_cmbCustomerZip.SelectedItem is not ZoneItem zone)
        {
            throw new InvalidOperationException("Elige la zona (C.P.) del cliente. Si la lista está vacía, agrega un nodo de entrega con C.P. en la sección «Red y Unidades».");
        }

        Customer customer = _warehouse.RegisterCustomer(_txtCustomerName.Text, _txtCustomerPhone.Text, _txtCustomerAddress.Text, zone.Zip);
        _txtCustomerName.Clear();
        _txtCustomerPhone.Clear();
        _txtCustomerAddress.Clear();
        RefreshCustomers();
        SetStatus($"Cliente {customer.Id} registrado.");
    }

    private void AddDraftPackage()
    {
        if (!Ui.TryParseDouble(_txtWeight.Text, out double weight)
            || !Ui.TryParseDouble(_txtLength.Text, out double length)
            || !Ui.TryParseDouble(_txtWidth.Text, out double width)
            || !Ui.TryParseDouble(_txtHeight.Text, out double height))
        {
            throw new ArgumentException("El peso y las dimensiones deben ser números válidos.");
        }

        ServiceType service = _cmbService.SelectedIndex == 1 ? ServiceType.Express : ServiceType.Standard;
        PackageDraft draft = new(weight, length, width, height, _txtZip.Text.Trim(), service);
        draft.Validate();
        _warehouse.EnsureCovered(draft.DestinationZip);   // solo zonas cubiertas por la red

        // Verifica que el acumulado del borrador no supere el vehículo con mayor carga y espacio
        (double totalKg, double totalM3) = CalculateDraftTotals(draft);
        _fleet.EnsureOrderFitsCapacity(totalKg, totalM3);

        _drafts.Add(draft);
        RefreshDraft();
        SetStatus($"Paquete para {_network.DescribeZip(draft.DestinationZip)} agregado al borrador ({_drafts.Count} en total).");
    }

    private void RemoveDraftPackage()
    {
        if (_lvDraft.SelectedIndices.Count == 0)
        {
            throw new InvalidOperationException("Primero selecciona un paquete del borrador.");
        }

        _drafts.RemoveAt(_lvDraft.SelectedIndices[0]);
        RefreshDraft();
    }

    private void CreateOrder()
    {
        if (_cmbOrderCustomer.SelectedItem is not Customer customer)
        {
            throw new InvalidOperationException("Primero selecciona un cliente (registra uno si la lista está vacía).");
        }

        // Revalida contra la capacidad máxima de la flota antes de crear el pedido
        if (_drafts.Count > 0)
        {
            (double totalKg, double totalM3) = CalculateDraftTotals();
            _fleet.EnsureOrderFitsCapacity(totalKg, totalM3);
        }

        _dispatch.AutoRelease = _chkAutoRelease.Checked;
        Order order = _dispatch.SubmitOrder(customer, _drafts.ToArray());
        _drafts.Clear();
        RefreshDraft();
        RefreshAll();
        SetStatus($"Pedido {order.Id} creado: {order.PackageCount} paquete(s), {order.Service}, {order.TotalWeightKg:0.##} kg, destino {DestinationText(order)}.");
    }

    private void ApplyBuffer()
    {
        if (!int.TryParse(_txtBufferCapacity.Text, out int capacity) || capacity < 1 || capacity > 100_000)
        {
            throw new ArgumentException("La capacidad debe ser un entero entre 1 y 100,000.");
        }

        bool dynamicMode = _cmbBufferKind.SelectedIndex == 1;
        if (!_warehouse.ConfigureBuffer(dynamicMode, capacity))
        {
            throw new InvalidOperationException(
                "El buffer debe estar vacío antes de reemplazarlo. Libera o cancela primero los pedidos en espera.");
        }

        RefreshBuffer();
        SetStatus($"Buffer {_warehouse.Buffer.Kind} configurado con {capacity} espacio(s).");
    }

    private void ReleaseAll()
    {
        int released = _dispatch.ReleaseAll();
        RefreshAll();
        SetStatus($"{released} pedido(s) liberado(s) a la cola de prioridad.");
    }

    private (double WeightKg, double VolumeM3) CalculateDraftTotals(PackageDraft? extra = null)
    {
        double totalKg = 0;
        double totalM3 = 0;
        for (int i = 0; i < _drafts.Count; i++)
        {
            PackageDraft d = _drafts[i];
            totalKg += d.WeightKg;
            totalM3 += (d.LengthCm * d.WidthCm * d.HeightCm) / 1_000_000.0;
        }

        if (extra is not null)
        {
            totalKg += extra.WeightKg;
            totalM3 += (extra.LengthCm * extra.WidthCm * extra.HeightCm) / 1_000_000.0;
        }

        return (totalKg, totalM3);
    }

    private void RefreshDraft()
    {
        PackageDraft[] drafts = _drafts.ToArray();
        ListViewItem[] rows = new ListViewItem[drafts.Length];
        for (int i = 0; i < drafts.Length; i++)
        {
            PackageDraft d = drafts[i];
            double volM3 = (d.LengthCm * d.WidthCm * d.HeightCm) / 1_000_000.0;
            rows[i] = Ui.Row(d, d.WeightKg.ToString("0.##"), $"{d.LengthCm:0.##}×{d.WidthCm:0.##}×{d.HeightCm:0.##}",
                volM3.ToString("0.####"), _network.DescribeZip(d.DestinationZip), ServiceText(d.Service));
        }

        Ui.Fill(_lvDraft, rows);
    }

    private void RefreshCustomers()
    {
        Customer[] customers = _warehouse.GetCustomers();
        ListViewItem[] rows = new ListViewItem[customers.Length];
        for (int i = 0; i < customers.Length; i++)
        {
            Customer c = customers[i];
            rows[i] = Ui.Row(c, c.Id, c.Name, c.Phone, c.Address, c.ZipCode);
        }

        Ui.Fill(_lvCustomers, rows);

        // Al reconstruir el combo no se sobrescribe el C.P. que el operador está capturando
        _refreshingCustomers = true;
        try
        {
            object? selected = _cmbOrderCustomer.SelectedItem;
            _cmbOrderCustomer.Items.Clear();
            foreach (Customer customer in customers)
            {
                _cmbOrderCustomer.Items.Add(customer);
            }

            if (selected is not null && _cmbOrderCustomer.Items.Contains(selected))
            {
                _cmbOrderCustomer.SelectedItem = selected;
            }
            else if (_cmbOrderCustomer.Items.Count > 0)
            {
                _cmbOrderCustomer.SelectedIndex = 0;
                if (selected is null)
                {
                    FillZipFromCustomer(force: true);   // primera carga: inicia con la zona del primer cliente
                }
            }
        }
        finally
        {
            _refreshingCustomers = false;
        }
    }

    /// <summary>Al elegir un cliente, el C.P. de destino del paquete se propone con el C.P. del cliente (se puede cambiar).</summary>
    private void FillZipFromCustomer(bool force = false)
    {
        if ((_refreshingCustomers && !force) || _cmbOrderCustomer.SelectedItem is not Customer customer)
        {
            return;
        }

        if (customer.ZipCode.Length > 0)
        {
            _txtZip.Text = customer.ZipCode;
        }
    }

    private void RefreshBuffer()
    {
        var buffer = _warehouse.Buffer;
        _lblBufferInfo.Text = $"Buffer {buffer.Kind}: {buffer.Count} / {buffer.Capacity} espacios usados   |   " +
                              $"arreglo interno: aprox. {buffer.EstimatedMemoryBytes:N0} bytes";
        _barBuffer.Value = buffer.Capacity == 0 ? 0 : Math.Min(100, buffer.Count * 100 / buffer.Capacity);

        Order[] waiting = buffer.ToArray();
        ListViewItem[] rows = new ListViewItem[waiting.Length];
        for (int i = 0; i < waiting.Length; i++)
        {
            Order o = waiting[i];
            rows[i] = Ui.Row(o, o.Id, o.Customer.Name, ServiceText(o.Service), o.PackageCount.ToString(),
                o.TotalWeightKg.ToString("0.##"), o.Status.ToString(), o.ArrivalSequence.ToString(), DestinationText(o));
        }

        Ui.Fill(_lvBuffer, rows);
    }
}
