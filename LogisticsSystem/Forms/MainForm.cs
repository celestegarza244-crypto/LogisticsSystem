using System.Text.Json;
using LogisticsSystem.DataStructures;
using LogisticsSystem.Models;
using LogisticsSystem.Services;

namespace LogisticsSystem.Forms
{
    public partial class MainForm : Form
    {
        private PackageCatalog _catalog = new(IndexKind.HashTable);
        private VehicleFleet _fleet = new();
        private DistributionNetwork _network = new();
        private WarehouseService _warehouse;
        private DispatchService _dispatch;
        private DijkstraRouter _router;
        private DeliveryPlanner _planner;

        private Button[] _navButtons = Array.Empty<Button>();

        private static readonly (string Title, string Subtitle)[] SectionHeaders =
        {
            ("Recepción y Pedidos", "Registro de clientes, armado de pedidos y control del buffer de entrada al almacén"),
            ("Despacho y Flota", "Priorización de envíos Express/FIFO, asignación óptima a unidades y auditoría"),
            ("Rutas y Mapa", "Cálculo de rutas óptimas punto a punto, planificación de reparto vehicular y hoja de ruta"),
            ("Inventario y Catálogo", "Consulta por guía, gestión de ubicaciones y clasificación del inventario"),
            ("Red y Unidades", "Administración de nodos de cobertura, conexiones viales y flota de transporte"),
            ("Análisis de Rendimiento", "Comparativa de eficiencia en algoritmos de búsqueda y ordenamiento sobre grandes volúmenes")
        };

        public MainForm()
        {
            InitializeComponent();
            SetupNavigation();
            _cmbFilterStatus.SelectedIndex = 0;
            _cmbFilterService.SelectedIndex = 0;
            Order.DispatchMode = DispatchPriorityMode.ExpressThenLargestFirst;

            _warehouse = new WarehouseService(_catalog, 10, _network);
            _dispatch = new DispatchService(_warehouse, _fleet) { EnforceFleetCapacityOnSubmit = true };
            _router = new DijkstraRouter(_network);
            _planner = new DeliveryPlanner(_network, _router);

            RefreshAll();
            SelectSection(0);
            SetStatus("Sistema iniciado vacío. Pulsa «Cargar datos JSON» para importar un archivo de datos.");
        }

        private void LoadDataFromJson()
        {
            string defaultDir = Path.Combine(AppContext.BaseDirectory, "Data");
            using OpenFileDialog dialog = new()
            {
                Title = "Seleccionar archivo JSON de datos",
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
                InitialDirectory = Directory.Exists(defaultDir) ? defaultDir : AppContext.BaseDirectory,
                FileName = "demo_data.json"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                IndexKind indexKind = _cmbIndexKind.SelectedIndex == 1
                    ? IndexKind.BinarySearchTree
                    : IndexKind.HashTable;

                PackageCatalog newCatalog = new(indexKind);
                VehicleFleet newFleet = new();
                DistributionNetwork newNetwork = new();
                WarehouseService newWarehouse = new(newCatalog, 10, newNetwork);
                DispatchService newDispatch = new(newWarehouse, newFleet);
                DijkstraRouter newRouter = new(newNetwork);
                DeliveryPlanner newPlanner = new(newNetwork, newRouter);

                // Carga de catálogo inicial desde JSON y activación del límite de flota para nuevos pedidos
                DemoData.Seed(newWarehouse, newFleet, newNetwork, dialog.FileName);
                DemoData.SeedOrders(newDispatch, newWarehouse, dialog.FileName);
                newDispatch.EnforceFleetCapacityOnSubmit = true;

                _catalog = newCatalog;
                _fleet = newFleet;
                _network = newNetwork;
                _warehouse = newWarehouse;
                _dispatch = newDispatch;
                _router = newRouter;
                _planner = newPlanner;

                _drafts.Clear();
                _lastRoute = null;
                _lastPlan = null;
                _lastSheetName = null;
                _routeNodeCount = -1;
                _routeEdgeCount = -1;

                RefreshDraft();
                RefreshAll();
                SetStatus(
                    $"Datos cargados desde {Path.GetFileName(dialog.FileName)}: " +
                    $"{_fleet.Count} unidad(es), {_network.NodeCount} nodo(s), " +
                    $"{_warehouse.GetCustomers().Length} cliente(s), {_dispatch.QueuedCount} pedido(s).");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                throw new InvalidOperationException("No se pudo leer el archivo JSON: " + ex.Message);
            }
        }

        private void SetupNavigation()
        {
            _navButtons = new[]
            {
                navReception,
                navDispatch,
                navRoutes,
                navCatalog,
                navNetwork,
                navAnalytics
            };

            for (int i = 0; i < _navButtons.Length; i++)
            {
                int index = i;
                _navButtons[i].Click += (_, _) => SelectSection(index);
            }
        }

        private void SelectSection(int index)
        {
            if (index < 0 || index >= _navButtons.Length)
            {
                return;
            }

            tabs.SelectedIndex = index;
            _lblViewTitle.Text = SectionHeaders[index].Title;
            _lblViewSubtitle.Text = SectionHeaders[index].Subtitle;

            for (int i = 0; i < _navButtons.Length; i++)
            {
                bool active = i == index;
                _navButtons[i].BackColor = active ? Color.FromArgb(37, 99, 235) : Color.FromArgb(17, 24, 39);
                _navButtons[i].ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
                _navButtons[i].Font = new Font("Segoe UI", 9.5f, active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void SetStatus(string message) => _statusLabel.Text = message;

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
            RefreshKpis();
        }

        private void RefreshKpis()
        {
            _lblKpiBufferValue.Text = $"{_warehouse.Buffer.Count} / {_warehouse.Buffer.Capacity}";
            _lblKpiQueueValue.Text = $"{_dispatch.GetQueueSnapshot().Length} ped.";

            Vehicle[] vehicles = _fleet.ToArray();
            int busy = 0;
            for (int i = 0; i < vehicles.Length; i++)
            {
                if (vehicles[i].AssignedOrderCount > 0)
                {
                    busy++;
                }
            }

            _lblKpiFleetValue.Text = $"{busy} / {vehicles.Length} unid.";
            _lblKpiCatalogValue.Text = $"{_catalog.Count:N0} paq.";
        }

        private static string ServiceText(ServiceType service) => service == ServiceType.Express ? "Express" : "Estándar";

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
