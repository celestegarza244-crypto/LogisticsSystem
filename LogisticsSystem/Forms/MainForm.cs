using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms
{

    /// <summary>Ventana principal: una pestaña por área del sistema (recepción, despacho, catálogo, red/flota y rutas).</summary>
    public partial class MainForm : Form
    {
        private readonly PackageCatalog _catalog = new(IndexKind.HashTable);
        private readonly VehicleFleet _fleet = new();
        private readonly DistributionNetwork _network = new();
        private readonly WarehouseService _warehouse;
        private readonly DispatchService _dispatch;
        private readonly DijkstraRouter _router;

        /// <summary>Construye la ventana (diseño en MainForm.Designer.cs), los servicios y los datos de demostración.</summary>
        public MainForm()
        {
            InitializeComponent();

            _warehouse = new WarehouseService(_catalog);
            _dispatch = new DispatchService(_warehouse, _fleet);
            _router = new DijkstraRouter(_network);
            DemoData.Seed(_warehouse, _fleet, _network);

            RefreshAll();
        }

        private void SetStatus(string message) => _statusLabel.Text = message;

        /// <summary>Ejecuta una acción y muestra los errores de dominio (buffer lleno, pila vacía...) como advertencia.</summary>
        private void Guard(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
            {
                SetStatus("Error: " + ex.Message);
                MessageBox.Show(this, ex.Message, "Operación no completada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshAll()
        {
            RefreshCustomers();
            RefreshBuffer();
            RefreshDispatch();
            RefreshCatalog();
            RefreshNetwork();
        }

        private static string ServiceText(ServiceType service) => service == ServiceType.Express ? "Express" : "Estándar";
    }
}
