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
        private readonly DeliveryPlanner _planner;

        /// <summary>Construye la ventana (diseño en MainForm.Designer.cs), los servicios y los datos de demostración.</summary>
        public MainForm()
        {
            InitializeComponent();

            // The warehouse receives the network so that customers and packages must belong to a covered zone (C.P.).
            _warehouse = new WarehouseService(_catalog, 10, _network);
            _dispatch = new DispatchService(_warehouse, _fleet);
            _router = new DijkstraRouter(_network);
            _planner = new DeliveryPlanner(_network, _router);
            DemoData.Seed(_warehouse, _fleet, _network);
            DemoData.SeedOrders(_dispatch, _warehouse);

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

        /// <summary>Zonas de destino distintas de los paquetes de un pedido, por nombre ("Col. Centro, Col. Hidalgo").</summary>
        private string DestinationText(Order order)
        {
            Package[] packages = order.GetPackages();
            string[] zips = new string[packages.Length];
            int count = 0;
            foreach (Package package in packages)
            {
                bool seen = false;
                for (int i = 0; i < count; i++)
                {
                    if (zips[i] == package.DestinationZip)
                    {
                        seen = true;
                        break;
                    }
                }

                if (!seen)
                {
                    zips[count] = package.DestinationZip;
                    count++;
                }
            }

            string[] names = new string[count];
            for (int i = 0; i < count; i++)
            {
                names[i] = _network.ZoneName(zips[i]);
            }

            return string.Join(", ", names);
        }
    }
}
