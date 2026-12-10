namespace LogisticsSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblSidebarFooter = new Label();
            navAnalytics = new Button();
            btnLoadJson = new Button();
            navNetwork = new Button();
            navCatalog = new Button();
            navRoutes = new Button();
            navDispatch = new Button();
            navReception = new Button();
            pnlBrand = new Panel();
            lblBrandSubtitle = new Label();
            lblBrandTitle = new Label();
            pnlHeader = new Panel();
            pnlKpiCatalog = new Panel();
            lblKpiCatalogTitle = new Label();
            _lblKpiCatalogValue = new Label();
            pnlKpiFleet = new Panel();
            lblKpiFleetTitle = new Label();
            _lblKpiFleetValue = new Label();
            pnlKpiQueue = new Panel();
            lblKpiQueueTitle = new Label();
            _lblKpiQueueValue = new Label();
            pnlKpiBuffer = new Panel();
            lblKpiBufferTitle = new Label();
            _lblKpiBufferValue = new Label();
            _lblViewSubtitle = new Label();
            _lblViewTitle = new Label();
            pnlMainHost = new Panel();
            tabs = new TabControl();
            tabReception = new TabPage();
            gbBuffer = new GroupBox();
            lblBufferKind = new Label();
            _cmbBufferKind = new ComboBox();
            lblBufferCapacity = new Label();
            _txtBufferCapacity = new TextBox();
            btnApplyBuffer = new Button();
            btnReleaseAll = new Button();
            _lblBufferInfo = new Label();
            _barBuffer = new ProgressBar();
            _lvBuffer = new ListView();
            colBuffer1 = new ColumnHeader();
            colBuffer2 = new ColumnHeader();
            colBuffer3 = new ColumnHeader();
            colBuffer4 = new ColumnHeader();
            colBuffer5 = new ColumnHeader();
            colBuffer6 = new ColumnHeader();
            colBuffer7 = new ColumnHeader();
            colBuffer8 = new ColumnHeader();
            gbOrder = new GroupBox();
            lblOrderCustomer = new Label();
            _cmbOrderCustomer = new ComboBox();
            lblWeight = new Label();
            _txtWeight = new TextBox();
            lblLength = new Label();
            _txtLength = new TextBox();
            lblWidth = new Label();
            _txtWidth = new TextBox();
            lblHeight = new Label();
            _txtHeight = new TextBox();
            lblZip = new Label();
            _txtZip = new TextBox();
            lblService = new Label();
            _cmbService = new ComboBox();
            btnAddPackage = new Button();
            _lvDraft = new ListView();
            colDraft1 = new ColumnHeader();
            colDraft2 = new ColumnHeader();
            colDraft3 = new ColumnHeader();
            colDraft4 = new ColumnHeader();
            colDraft5 = new ColumnHeader();
            btnRemovePackage = new Button();
            btnCreateOrder = new Button();
            _chkAutoRelease = new CheckBox();
            gbCustomers = new GroupBox();
            _lvCustomers = new ListView();
            colCustomers1 = new ColumnHeader();
            colCustomers2 = new ColumnHeader();
            colCustomers3 = new ColumnHeader();
            colCustomers4 = new ColumnHeader();
            colCustomers5 = new ColumnHeader();
            gbCustomer = new GroupBox();
            lblCustomerName = new Label();
            _txtCustomerName = new TextBox();
            lblCustomerPhone = new Label();
            _txtCustomerPhone = new TextBox();
            lblCustomerAddress = new Label();
            _txtCustomerAddress = new TextBox();
            lblCustomerZip = new Label();
            _cmbCustomerZip = new ComboBox();
            btnRegisterCustomer = new Button();
            tabDispatch = new TabPage();
            gbAudit = new GroupBox();
            _lblAuditInfo = new Label();
            _lvAudit = new ListView();
            colAudit1 = new ColumnHeader();
            colAudit2 = new ColumnHeader();
            colAudit3 = new ColumnHeader();
            colAudit4 = new ColumnHeader();
            colAudit5 = new ColumnHeader();
            gbDispatched = new GroupBox();
            _lvDispatched = new ListView();
            colDispatched1 = new ColumnHeader();
            colDispatched2 = new ColumnHeader();
            colDispatched3 = new ColumnHeader();
            colDispatched4 = new ColumnHeader();
            colDispatched5 = new ColumnHeader();
            colDispatched6 = new ColumnHeader();
            colDispatched7 = new ColumnHeader();
            gbFleetLoad = new GroupBox();
            lblFleetNote = new Label();
            _lvFleet = new ListView();
            colFleet1 = new ColumnHeader();
            colFleet2 = new ColumnHeader();
            colFleet3 = new ColumnHeader();
            colFleet4 = new ColumnHeader();
            colFleet5 = new ColumnHeader();
            colFleet6 = new ColumnHeader();
            colFleet7 = new ColumnHeader();
            gbQueue = new GroupBox();
            _cmbDispatchPolicy = new ComboBox();
            _lblQueueInfo = new Label();
            _lvQueue = new ListView();
            colQueue1 = new ColumnHeader();
            colQueue2 = new ColumnHeader();
            colQueue3 = new ColumnHeader();
            colQueue4 = new ColumnHeader();
            colQueue5 = new ColumnHeader();
            colQueue6 = new ColumnHeader();
            colQueue7 = new ColumnHeader();
            colQueue8 = new ColumnHeader();
            btnDispatchNext = new Button();
            btnCancelSelected = new Button();
            btnUndoLast = new Button();
            tabRoutes = new TabPage();
            gbTrace = new GroupBox();
            _lvTrace = new ListView();
            colTrace1 = new ColumnHeader();
            colTrace2 = new ColumnHeader();
            colTrace3 = new ColumnHeader();
            colTrace4 = new ColumnHeader();
            colTrace5 = new ColumnHeader();
            gbDistances = new GroupBox();
            _lvDistances = new ListView();
            colDist1 = new ColumnHeader();
            colDist2 = new ColumnHeader();
            colDist3 = new ColumnHeader();
            colDist4 = new ColumnHeader();
            gbSheet = new GroupBox();
            _txtRouteSheet = new TextBox();
            gbMap = new GroupBox();
            _map = new NetworkMapPanel();
            gbRoute = new GroupBox();
            lblRouteFrom = new Label();
            _cmbRouteFrom = new ComboBox();
            lblRouteTo = new Label();
            _cmbRouteTo = new ComboBox();
            btnCalculateRoute = new Button();
            lblRouteVehicle = new Label();
            _cmbRouteVehicle = new ComboBox();
            btnDeliveryRoute = new Button();
            btnCompleteDelivery = new Button();
            btnSaveRouteSheet = new Button();
            lblRoadBlock = new Label();
            _cmbRoadBlock = new ComboBox();
            btnToggleRoadBlock = new Button();
            btnUnblockAllRoads = new Button();
            _lblBlockedCount = new Label();
            _lblRouteSummary = new Label();
            tabCatalog = new TabPage();
            subTabsCatalog = new TabControl();
            subTabInventory = new TabPage();
            gbInventory = new GroupBox();
            _lblStructure = new Label();
            _lblInventory = new Label();
            lblFilterStatus = new Label();
            _cmbFilterStatus = new ComboBox();
            lblFilterService = new Label();
            _cmbFilterService = new ComboBox();
            btnClearInventoryFilters = new Button();
            _chkShowDelivered = new CheckBox();
            btnRefreshCatalog = new Button();
            _lvInventory = new ListView();
            colInventory1 = new ColumnHeader();
            colInventory2 = new ColumnHeader();
            colInventory3 = new ColumnHeader();
            colInventory4 = new ColumnHeader();
            colInventory5 = new ColumnHeader();
            colInventory6 = new ColumnHeader();
            colInventory7 = new ColumnHeader();
            subTabSorted = new TabPage();
            _lvSortedCatalog = new ListView();
            colSorted1 = new ColumnHeader();
            colSorted2 = new ColumnHeader();
            colSorted3 = new ColumnHeader();
            colSorted4 = new ColumnHeader();
            colSorted5 = new ColumnHeader();
            colSorted6 = new ColumnHeader();
            colSorted7 = new ColumnHeader();
            colSorted8 = new ColumnHeader();
            gbSortBatch = new GroupBox();
            lblSortCriterion = new Label();
            _cmbSortCriterion = new ComboBox();
            lblSortAlgorithm = new Label();
            _cmbSortAlgorithm = new ComboBox();
            btnSortCatalog = new Button();
            _lblSortResult = new Label();
            gbIndex = new GroupBox();
            lblIndexKind = new Label();
            _cmbIndexKind = new ComboBox();
            btnApplyIndex = new Button();
            lblSearchGuide = new Label();
            _txtSearchGuide = new TextBox();
            btnSearch = new Button();
            btnDelete = new Button();
            lblLocation = new Label();
            _txtLocation = new TextBox();
            btnUpdateLocation = new Button();
            _lblSearchResult = new Label();
            lblDemo = new Label();
            _txtDemoCount = new TextBox();
            btnGenerateDemo = new Button();
            tabNetwork = new TabPage();
            gbFleetList = new GroupBox();
            _lvFleetEditor = new ListView();
            colFleetEditor1 = new ColumnHeader();
            colFleetEditor2 = new ColumnHeader();
            colFleetEditor3 = new ColumnHeader();
            colFleetEditor4 = new ColumnHeader();
            colFleetEditor5 = new ColumnHeader();
            colFleetEditor6 = new ColumnHeader();
            colFleetEditor7 = new ColumnHeader();
            gbNodes = new GroupBox();
            _lblNetworkInfo = new Label();
            _lvNodes = new ListView();
            colNodes1 = new ColumnHeader();
            colNodes2 = new ColumnHeader();
            colNodes3 = new ColumnHeader();
            colNodes6 = new ColumnHeader();
            colNodes4 = new ColumnHeader();
            colNodes5 = new ColumnHeader();
            gbFleetEditor = new GroupBox();
            lblPlate = new Label();
            _txtPlate = new TextBox();
            lblVehicleDescription = new Label();
            _txtVehicleDescription = new TextBox();
            lblVehicleCapacity = new Label();
            _txtVehicleCapacity = new TextBox();
            lblVehicleVolume = new Label();
            _txtVehicleVolume = new TextBox();
            btnAddVehicle = new Button();
            gbRoad = new GroupBox();
            lblRoadFrom = new Label();
            _cmbRoadFrom = new ComboBox();
            lblRoadTo = new Label();
            _cmbRoadTo = new ComboBox();
            lblRoadKm = new Label();
            _txtRoadKm = new TextBox();
            _chkBidirectional = new CheckBox();
            btnAddRoad = new Button();
            gbNode = new GroupBox();
            lblNodeName = new Label();
            _txtNodeName = new TextBox();
            lblNodeType = new Label();
            _cmbNodeType = new ComboBox();
            lblNodeZip = new Label();
            _txtNodeZip = new TextBox();
            btnAddNode = new Button();
            tabSorting = new TabPage();
            subTabsAnalytics = new TabControl();
            subTabSearchBench = new TabPage();
            gbBench = new GroupBox();
            lblSearches = new Label();
            _txtSearches = new TextBox();
            _btnBenchmark = new Button();
            _lblBenchmark = new Label();
            _lvBenchmark = new ListView();
            colBenchmark1 = new ColumnHeader();
            colBenchmark2 = new ColumnHeader();
            colBenchmark3 = new ColumnHeader();
            colBenchmark4 = new ColumnHeader();
            colBenchmark5 = new ColumnHeader();
            colBenchmark6 = new ColumnHeader();
            colBenchmark7 = new ColumnHeader();
            colBenchmark8 = new ColumnHeader();
            colBenchmark9 = new ColumnHeader();
            colBenchmark10 = new ColumnHeader();
            colBenchmark11 = new ColumnHeader();
            _chart = new BenchmarkChart();
            subTabSortBench = new TabPage();
            gbSortBench = new GroupBox();
            lblSortReps = new Label();
            _txtSortReps = new TextBox();
            btnSortBenchmark = new Button();
            btnSortExport = new Button();
            _lblSortBenchmark = new Label();
            _lvSortBench = new ListView();
            colSortBench1 = new ColumnHeader();
            colSortBench2 = new ColumnHeader();
            colSortBench3 = new ColumnHeader();
            colSortBench4 = new ColumnHeader();
            colSortBench5 = new ColumnHeader();
            colSortBench6 = new ColumnHeader();
            colSortBench7 = new ColumnHeader();
            colSortBench8 = new ColumnHeader();
            _sortChart = new SortBenchmarkChart();
            colDraft6 = new ColumnHeader();
            statusStrip = new StatusStrip();
            _statusLabel = new ToolStripStatusLabel();
            pnlSidebar.SuspendLayout();
            pnlBrand.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlKpiCatalog.SuspendLayout();
            pnlKpiFleet.SuspendLayout();
            pnlKpiQueue.SuspendLayout();
            pnlKpiBuffer.SuspendLayout();
            pnlMainHost.SuspendLayout();
            tabs.SuspendLayout();
            tabReception.SuspendLayout();
            gbBuffer.SuspendLayout();
            gbOrder.SuspendLayout();
            gbCustomers.SuspendLayout();
            gbCustomer.SuspendLayout();
            tabDispatch.SuspendLayout();
            gbAudit.SuspendLayout();
            gbDispatched.SuspendLayout();
            gbFleetLoad.SuspendLayout();
            gbQueue.SuspendLayout();
            tabRoutes.SuspendLayout();
            gbTrace.SuspendLayout();
            gbDistances.SuspendLayout();
            gbSheet.SuspendLayout();
            gbMap.SuspendLayout();
            gbRoute.SuspendLayout();
            tabCatalog.SuspendLayout();
            subTabsCatalog.SuspendLayout();
            subTabInventory.SuspendLayout();
            gbInventory.SuspendLayout();
            subTabSorted.SuspendLayout();
            gbSortBatch.SuspendLayout();
            gbIndex.SuspendLayout();
            tabNetwork.SuspendLayout();
            gbFleetList.SuspendLayout();
            gbNodes.SuspendLayout();
            gbFleetEditor.SuspendLayout();
            gbRoad.SuspendLayout();
            gbNode.SuspendLayout();
            tabSorting.SuspendLayout();
            subTabsAnalytics.SuspendLayout();
            subTabSearchBench.SuspendLayout();
            gbBench.SuspendLayout();
            subTabSortBench.SuspendLayout();
            gbSortBench.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(17, 24, 39);
            pnlSidebar.Controls.Add(btnLoadJson);
            pnlSidebar.Controls.Add(lblSidebarFooter);
            pnlSidebar.Controls.Add(navAnalytics);
            pnlSidebar.Controls.Add(navNetwork);
            pnlSidebar.Controls.Add(navCatalog);
            pnlSidebar.Controls.Add(navRoutes);
            pnlSidebar.Controls.Add(navDispatch);
            pnlSidebar.Controls.Add(navReception);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(224, 749);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLoadJson
            // 
            btnLoadJson.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLoadJson.BackColor = Color.FromArgb(5, 150, 105);
            btnLoadJson.Cursor = Cursors.Hand;
            btnLoadJson.FlatAppearance.BorderSize = 0;
            btnLoadJson.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnLoadJson.FlatStyle = FlatStyle.Flat;
            btnLoadJson.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoadJson.ForeColor = Color.White;
            btnLoadJson.Location = new Point(12, 636);
            btnLoadJson.Name = "btnLoadJson";
            btnLoadJson.Size = new Size(200, 40);
            btnLoadJson.TabIndex = 8;
            btnLoadJson.Text = "Cargar datos JSON";
            btnLoadJson.UseVisualStyleBackColor = false;
            btnLoadJson.Click += btnLoadJson_Click;
            // 
            // lblSidebarFooter
            // 
            lblSidebarFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSidebarFooter.Font = new Font("Segoe UI", 8F);
            lblSidebarFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblSidebarFooter.Location = new Point(18, 694);
            lblSidebarFooter.Name = "lblSidebarFooter";
            lblSidebarFooter.Size = new Size(190, 36);
            lblSidebarFooter.TabIndex = 0;
            lblSidebarFooter.Text = "Centro de Control Logístico\nFlujo Operativo Integrado";
            // 
            // navAnalytics
            // 
            navAnalytics.BackColor = Color.FromArgb(17, 24, 39);
            navAnalytics.Cursor = Cursors.Hand;
            navAnalytics.FlatAppearance.BorderSize = 0;
            navAnalytics.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navAnalytics.FlatStyle = FlatStyle.Flat;
            navAnalytics.Font = new Font("Segoe UI", 9.5F);
            navAnalytics.ForeColor = Color.FromArgb(203, 213, 225);
            navAnalytics.Location = new Point(12, 330);
            navAnalytics.Name = "navAnalytics";
            navAnalytics.Padding = new Padding(12, 0, 0, 0);
            navAnalytics.Size = new Size(200, 42);
            navAnalytics.TabIndex = 6;
            navAnalytics.Text = "Análisis de Rendimiento";
            navAnalytics.TextAlign = ContentAlignment.MiddleLeft;
            navAnalytics.UseVisualStyleBackColor = false;
            // 
            // navNetwork
            // 
            navNetwork.BackColor = Color.FromArgb(17, 24, 39);
            navNetwork.Cursor = Cursors.Hand;
            navNetwork.FlatAppearance.BorderSize = 0;
            navNetwork.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navNetwork.FlatStyle = FlatStyle.Flat;
            navNetwork.Font = new Font("Segoe UI", 9.5F);
            navNetwork.ForeColor = Color.FromArgb(203, 213, 225);
            navNetwork.Location = new Point(12, 282);
            navNetwork.Name = "navNetwork";
            navNetwork.Padding = new Padding(12, 0, 0, 0);
            navNetwork.Size = new Size(200, 42);
            navNetwork.TabIndex = 5;
            navNetwork.Text = "Red y Unidades";
            navNetwork.TextAlign = ContentAlignment.MiddleLeft;
            navNetwork.UseVisualStyleBackColor = false;
            // 
            // navCatalog
            // 
            navCatalog.BackColor = Color.FromArgb(17, 24, 39);
            navCatalog.Cursor = Cursors.Hand;
            navCatalog.FlatAppearance.BorderSize = 0;
            navCatalog.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navCatalog.FlatStyle = FlatStyle.Flat;
            navCatalog.Font = new Font("Segoe UI", 9.5F);
            navCatalog.ForeColor = Color.FromArgb(203, 213, 225);
            navCatalog.Location = new Point(12, 234);
            navCatalog.Name = "navCatalog";
            navCatalog.Padding = new Padding(12, 0, 0, 0);
            navCatalog.Size = new Size(200, 42);
            navCatalog.TabIndex = 4;
            navCatalog.Text = "Inventario y Catálogo";
            navCatalog.TextAlign = ContentAlignment.MiddleLeft;
            navCatalog.UseVisualStyleBackColor = false;
            // 
            // navRoutes
            // 
            navRoutes.BackColor = Color.FromArgb(17, 24, 39);
            navRoutes.Cursor = Cursors.Hand;
            navRoutes.FlatAppearance.BorderSize = 0;
            navRoutes.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navRoutes.FlatStyle = FlatStyle.Flat;
            navRoutes.Font = new Font("Segoe UI", 9.5F);
            navRoutes.ForeColor = Color.FromArgb(203, 213, 225);
            navRoutes.Location = new Point(12, 186);
            navRoutes.Name = "navRoutes";
            navRoutes.Padding = new Padding(12, 0, 0, 0);
            navRoutes.Size = new Size(200, 42);
            navRoutes.TabIndex = 3;
            navRoutes.Text = "Rutas y Mapa";
            navRoutes.TextAlign = ContentAlignment.MiddleLeft;
            navRoutes.UseVisualStyleBackColor = false;
            // 
            // navDispatch
            // 
            navDispatch.BackColor = Color.FromArgb(17, 24, 39);
            navDispatch.Cursor = Cursors.Hand;
            navDispatch.FlatAppearance.BorderSize = 0;
            navDispatch.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navDispatch.FlatStyle = FlatStyle.Flat;
            navDispatch.Font = new Font("Segoe UI", 9.5F);
            navDispatch.ForeColor = Color.FromArgb(203, 213, 225);
            navDispatch.Location = new Point(12, 138);
            navDispatch.Name = "navDispatch";
            navDispatch.Padding = new Padding(12, 0, 0, 0);
            navDispatch.Size = new Size(200, 42);
            navDispatch.TabIndex = 2;
            navDispatch.Text = "Despacho y Flota";
            navDispatch.TextAlign = ContentAlignment.MiddleLeft;
            navDispatch.UseVisualStyleBackColor = false;
            // 
            // navReception
            // 
            navReception.BackColor = Color.FromArgb(17, 24, 39);
            navReception.Cursor = Cursors.Hand;
            navReception.FlatAppearance.BorderSize = 0;
            navReception.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navReception.FlatStyle = FlatStyle.Flat;
            navReception.Font = new Font("Segoe UI", 9.5F);
            navReception.ForeColor = Color.FromArgb(203, 213, 225);
            navReception.Location = new Point(12, 90);
            navReception.Name = "navReception";
            navReception.Padding = new Padding(12, 0, 0, 0);
            navReception.Size = new Size(200, 42);
            navReception.TabIndex = 1;
            navReception.Text = "Recepción y Pedidos";
            navReception.TextAlign = ContentAlignment.MiddleLeft;
            navReception.UseVisualStyleBackColor = false;
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(15, 23, 42);
            pnlBrand.Controls.Add(lblBrandSubtitle);
            pnlBrand.Controls.Add(lblBrandTitle);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(224, 72);
            pnlBrand.TabIndex = 7;
            // 
            // lblBrandSubtitle
            // 
            lblBrandSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSubtitle.Location = new Point(19, 40);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(190, 18);
            lblBrandSubtitle.TabIndex = 0;
            lblBrandSubtitle.Text = "Operaciones y Enrutamiento";
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(18, 14);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(190, 24);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "LOGÍSTICA PRO";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pnlKpiCatalog);
            pnlHeader.Controls.Add(pnlKpiFleet);
            pnlHeader.Controls.Add(pnlKpiQueue);
            pnlHeader.Controls.Add(pnlKpiBuffer);
            pnlHeader.Controls.Add(_lblViewSubtitle);
            pnlHeader.Controls.Add(_lblViewTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(224, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1146, 72);
            pnlHeader.TabIndex = 1;
            // 
            // pnlKpiCatalog
            // 
            pnlKpiCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlKpiCatalog.BackColor = Color.FromArgb(248, 250, 252);
            pnlKpiCatalog.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiCatalog.Controls.Add(lblKpiCatalogTitle);
            pnlKpiCatalog.Controls.Add(_lblKpiCatalogValue);
            pnlKpiCatalog.Location = new Point(1006, 12);
            pnlKpiCatalog.Name = "pnlKpiCatalog";
            pnlKpiCatalog.Size = new Size(124, 48);
            pnlKpiCatalog.TabIndex = 0;
            // 
            // lblKpiCatalogTitle
            // 
            lblKpiCatalogTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblKpiCatalogTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiCatalogTitle.Location = new Point(8, 5);
            lblKpiCatalogTitle.Name = "lblKpiCatalogTitle";
            lblKpiCatalogTitle.Size = new Size(108, 15);
            lblKpiCatalogTitle.TabIndex = 0;
            lblKpiCatalogTitle.Text = "INVENTARIO";
            // 
            // _lblKpiCatalogValue
            // 
            _lblKpiCatalogValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblKpiCatalogValue.ForeColor = Color.FromArgb(30, 41, 59);
            _lblKpiCatalogValue.Location = new Point(8, 22);
            _lblKpiCatalogValue.Name = "_lblKpiCatalogValue";
            _lblKpiCatalogValue.Size = new Size(108, 20);
            _lblKpiCatalogValue.TabIndex = 1;
            _lblKpiCatalogValue.Text = "0";
            // 
            // pnlKpiFleet
            // 
            pnlKpiFleet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlKpiFleet.BackColor = Color.FromArgb(248, 250, 252);
            pnlKpiFleet.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiFleet.Controls.Add(lblKpiFleetTitle);
            pnlKpiFleet.Controls.Add(_lblKpiFleetValue);
            pnlKpiFleet.Location = new Point(874, 12);
            pnlKpiFleet.Name = "pnlKpiFleet";
            pnlKpiFleet.Size = new Size(124, 48);
            pnlKpiFleet.TabIndex = 1;
            // 
            // lblKpiFleetTitle
            // 
            lblKpiFleetTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblKpiFleetTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiFleetTitle.Location = new Point(8, 5);
            lblKpiFleetTitle.Name = "lblKpiFleetTitle";
            lblKpiFleetTitle.Size = new Size(108, 15);
            lblKpiFleetTitle.TabIndex = 0;
            lblKpiFleetTitle.Text = "FLOTA ACTIVA";
            // 
            // _lblKpiFleetValue
            // 
            _lblKpiFleetValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblKpiFleetValue.ForeColor = Color.FromArgb(5, 150, 105);
            _lblKpiFleetValue.Location = new Point(8, 22);
            _lblKpiFleetValue.Name = "_lblKpiFleetValue";
            _lblKpiFleetValue.Size = new Size(108, 20);
            _lblKpiFleetValue.TabIndex = 1;
            _lblKpiFleetValue.Text = "0";
            // 
            // pnlKpiQueue
            // 
            pnlKpiQueue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlKpiQueue.BackColor = Color.FromArgb(248, 250, 252);
            pnlKpiQueue.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiQueue.Controls.Add(lblKpiQueueTitle);
            pnlKpiQueue.Controls.Add(_lblKpiQueueValue);
            pnlKpiQueue.Location = new Point(742, 12);
            pnlKpiQueue.Name = "pnlKpiQueue";
            pnlKpiQueue.Size = new Size(124, 48);
            pnlKpiQueue.TabIndex = 2;
            // 
            // lblKpiQueueTitle
            // 
            lblKpiQueueTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblKpiQueueTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiQueueTitle.Location = new Point(8, 5);
            lblKpiQueueTitle.Name = "lblKpiQueueTitle";
            lblKpiQueueTitle.Size = new Size(108, 15);
            lblKpiQueueTitle.TabIndex = 0;
            lblKpiQueueTitle.Text = "EN COLA";
            // 
            // _lblKpiQueueValue
            // 
            _lblKpiQueueValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblKpiQueueValue.ForeColor = Color.FromArgb(217, 119, 6);
            _lblKpiQueueValue.Location = new Point(8, 22);
            _lblKpiQueueValue.Name = "_lblKpiQueueValue";
            _lblKpiQueueValue.Size = new Size(108, 20);
            _lblKpiQueueValue.TabIndex = 1;
            _lblKpiQueueValue.Text = "0";
            // 
            // pnlKpiBuffer
            // 
            pnlKpiBuffer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlKpiBuffer.BackColor = Color.FromArgb(248, 250, 252);
            pnlKpiBuffer.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiBuffer.Controls.Add(lblKpiBufferTitle);
            pnlKpiBuffer.Controls.Add(_lblKpiBufferValue);
            pnlKpiBuffer.Location = new Point(610, 12);
            pnlKpiBuffer.Name = "pnlKpiBuffer";
            pnlKpiBuffer.Size = new Size(124, 48);
            pnlKpiBuffer.TabIndex = 3;
            // 
            // lblKpiBufferTitle
            // 
            lblKpiBufferTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblKpiBufferTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiBufferTitle.Location = new Point(8, 5);
            lblKpiBufferTitle.Name = "lblKpiBufferTitle";
            lblKpiBufferTitle.Size = new Size(108, 15);
            lblKpiBufferTitle.TabIndex = 0;
            lblKpiBufferTitle.Text = "RECEPCIÓN";
            // 
            // _lblKpiBufferValue
            // 
            _lblKpiBufferValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblKpiBufferValue.ForeColor = Color.FromArgb(37, 99, 235);
            _lblKpiBufferValue.Location = new Point(8, 22);
            _lblKpiBufferValue.Name = "_lblKpiBufferValue";
            _lblKpiBufferValue.Size = new Size(108, 20);
            _lblKpiBufferValue.TabIndex = 1;
            _lblKpiBufferValue.Text = "0";
            // 
            // _lblViewSubtitle
            // 
            _lblViewSubtitle.Font = new Font("Segoe UI", 9F);
            _lblViewSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            _lblViewSubtitle.Location = new Point(21, 41);
            _lblViewSubtitle.Name = "_lblViewSubtitle";
            _lblViewSubtitle.Size = new Size(560, 20);
            _lblViewSubtitle.TabIndex = 4;
            _lblViewSubtitle.Text = "Registro de clientes, armado de pedidos y control del buffer de entrada al almacén";
            // 
            // _lblViewTitle
            // 
            _lblViewTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _lblViewTitle.ForeColor = Color.FromArgb(15, 23, 42);
            _lblViewTitle.Location = new Point(20, 11);
            _lblViewTitle.Name = "_lblViewTitle";
            _lblViewTitle.Size = new Size(520, 28);
            _lblViewTitle.TabIndex = 5;
            _lblViewTitle.Text = "Recepción y Pedidos";
            // 
            // pnlMainHost
            // 
            pnlMainHost.BackColor = Color.FromArgb(241, 245, 249);
            pnlMainHost.Controls.Add(tabs);
            pnlMainHost.Dock = DockStyle.Fill;
            pnlMainHost.Location = new Point(224, 72);
            pnlMainHost.Name = "pnlMainHost";
            pnlMainHost.Padding = new Padding(12, 10, 12, 8);
            pnlMainHost.Size = new Size(1146, 655);
            pnlMainHost.TabIndex = 2;
            // 
            // tabs
            // 
            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.Controls.Add(tabReception);
            tabs.Controls.Add(tabDispatch);
            tabs.Controls.Add(tabRoutes);
            tabs.Controls.Add(tabCatalog);
            tabs.Controls.Add(tabNetwork);
            tabs.Controls.Add(tabSorting);
            tabs.Dock = DockStyle.Fill;
            tabs.ItemSize = new Size(0, 1);
            tabs.Location = new Point(12, 10);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1122, 637);
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.TabIndex = 0;
            // 
            // tabReception
            // 
            tabReception.BackColor = Color.FromArgb(241, 245, 249);
            tabReception.Controls.Add(gbBuffer);
            tabReception.Controls.Add(gbOrder);
            tabReception.Controls.Add(gbCustomers);
            tabReception.Controls.Add(gbCustomer);
            tabReception.Location = new Point(4, 5);
            tabReception.Name = "tabReception";
            tabReception.Size = new Size(1114, 628);
            tabReception.TabIndex = 0;
            tabReception.Text = "Recepción y Pedidos";
            // 
            // gbBuffer
            // 
            gbBuffer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbBuffer.BackColor = Color.White;
            gbBuffer.Controls.Add(lblBufferKind);
            gbBuffer.Controls.Add(_cmbBufferKind);
            gbBuffer.Controls.Add(lblBufferCapacity);
            gbBuffer.Controls.Add(_txtBufferCapacity);
            gbBuffer.Controls.Add(btnApplyBuffer);
            gbBuffer.Controls.Add(btnReleaseAll);
            gbBuffer.Controls.Add(_lblBufferInfo);
            gbBuffer.Controls.Add(_barBuffer);
            gbBuffer.Controls.Add(_lvBuffer);
            gbBuffer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbBuffer.ForeColor = Color.FromArgb(30, 41, 59);
            gbBuffer.Location = new Point(429, 327);
            gbBuffer.Name = "gbBuffer";
            gbBuffer.Size = new Size(685, 302);
            gbBuffer.TabIndex = 0;
            gbBuffer.TabStop = false;
            gbBuffer.Text = "Recepción en almacén (buffer de entrada)";
            // 
            // lblBufferKind
            // 
            lblBufferKind.Font = new Font("Segoe UI", 9F);
            lblBufferKind.Location = new Point(14, 30);
            lblBufferKind.Name = "lblBufferKind";
            lblBufferKind.Size = new Size(55, 22);
            lblBufferKind.TabIndex = 0;
            lblBufferKind.Text = "Memoria";
            // 
            // _cmbBufferKind
            // 
            _cmbBufferKind.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbBufferKind.Font = new Font("Segoe UI", 9F);
            _cmbBufferKind.Items.AddRange(new object[] { "Estático", "Dinámico" });
            _cmbBufferKind.Location = new Point(72, 27);
            _cmbBufferKind.Name = "_cmbBufferKind";
            _cmbBufferKind.Size = new Size(96, 23);
            _cmbBufferKind.TabIndex = 1;
            // 
            // lblBufferCapacity
            // 
            lblBufferCapacity.Font = new Font("Segoe UI", 9F);
            lblBufferCapacity.Location = new Point(178, 30);
            lblBufferCapacity.Name = "lblBufferCapacity";
            lblBufferCapacity.Size = new Size(65, 22);
            lblBufferCapacity.TabIndex = 2;
            lblBufferCapacity.Text = "Capacidad";
            // 
            // _txtBufferCapacity
            // 
            _txtBufferCapacity.Font = new Font("Segoe UI", 9F);
            _txtBufferCapacity.Location = new Point(246, 27);
            _txtBufferCapacity.Name = "_txtBufferCapacity";
            _txtBufferCapacity.Size = new Size(52, 23);
            _txtBufferCapacity.TabIndex = 3;
            _txtBufferCapacity.Text = "10";
            // 
            // btnApplyBuffer
            // 
            btnApplyBuffer.BackColor = Color.FromArgb(241, 245, 249);
            btnApplyBuffer.Cursor = Cursors.Hand;
            btnApplyBuffer.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnApplyBuffer.FlatStyle = FlatStyle.Flat;
            btnApplyBuffer.Font = new Font("Segoe UI", 9F);
            btnApplyBuffer.ForeColor = Color.FromArgb(30, 41, 59);
            btnApplyBuffer.Location = new Point(306, 25);
            btnApplyBuffer.Name = "btnApplyBuffer";
            btnApplyBuffer.Size = new Size(185, 28);
            btnApplyBuffer.TabIndex = 4;
            btnApplyBuffer.Text = "Aplicar (requiere vacío)";
            btnApplyBuffer.UseVisualStyleBackColor = false;
            btnApplyBuffer.Click += btnApplyBuffer_Click;
            // 
            // btnReleaseAll
            // 
            btnReleaseAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReleaseAll.BackColor = Color.FromArgb(37, 99, 235);
            btnReleaseAll.Cursor = Cursors.Hand;
            btnReleaseAll.FlatAppearance.BorderSize = 0;
            btnReleaseAll.FlatStyle = FlatStyle.Flat;
            btnReleaseAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReleaseAll.ForeColor = Color.White;
            btnReleaseAll.Location = new Point(502, 25);
            btnReleaseAll.Name = "btnReleaseAll";
            btnReleaseAll.Size = new Size(170, 28);
            btnReleaseAll.TabIndex = 5;
            btnReleaseAll.Text = "Liberar todo a despacho";
            btnReleaseAll.UseVisualStyleBackColor = false;
            btnReleaseAll.Click += btnReleaseAll_Click;
            // 
            // _lblBufferInfo
            // 
            _lblBufferInfo.Font = new Font("Segoe UI", 8.5F);
            _lblBufferInfo.ForeColor = Color.FromArgb(100, 116, 139);
            _lblBufferInfo.Location = new Point(14, 60);
            _lblBufferInfo.Name = "_lblBufferInfo";
            _lblBufferInfo.Size = new Size(490, 18);
            _lblBufferInfo.TabIndex = 6;
            // 
            // _barBuffer
            // 
            _barBuffer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _barBuffer.Location = new Point(502, 60);
            _barBuffer.Name = "_barBuffer";
            _barBuffer.Size = new Size(170, 16);
            _barBuffer.TabIndex = 7;
            // 
            // _lvBuffer
            // 
            _lvBuffer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lvBuffer.BorderStyle = BorderStyle.FixedSingle;
            _lvBuffer.Columns.AddRange(new ColumnHeader[] { colBuffer1, colBuffer2, colBuffer3, colBuffer4, colBuffer5, colBuffer6, colBuffer7, colBuffer8 });
            _lvBuffer.Font = new Font("Segoe UI", 9F);
            _lvBuffer.FullRowSelect = true;
            _lvBuffer.GridLines = true;
            _lvBuffer.Location = new Point(14, 84);
            _lvBuffer.MultiSelect = false;
            _lvBuffer.Name = "_lvBuffer";
            _lvBuffer.Size = new Size(658, 205);
            _lvBuffer.TabIndex = 8;
            _lvBuffer.UseCompatibleStateImageBehavior = false;
            _lvBuffer.View = View.Details;
            // 
            // colBuffer1
            // 
            colBuffer1.Text = "Pedido";
            colBuffer1.Width = 75;
            // 
            // colBuffer2
            // 
            colBuffer2.Text = "Cliente";
            colBuffer2.Width = 120;
            // 
            // colBuffer3
            // 
            colBuffer3.Text = "Servicio";
            colBuffer3.Width = 75;
            // 
            // colBuffer4
            // 
            colBuffer4.Text = "Paq.";
            colBuffer4.Width = 45;
            // 
            // colBuffer5
            // 
            colBuffer5.Text = "Peso (kg)";
            colBuffer5.Width = 70;
            // 
            // colBuffer6
            // 
            colBuffer6.Text = "Estado";
            colBuffer6.Width = 80;
            // 
            // colBuffer7
            // 
            colBuffer7.Text = "Llegada";
            colBuffer7.Width = 65;
            // 
            // colBuffer8
            // 
            colBuffer8.Text = "Destino";
            colBuffer8.Width = 130;
            // 
            // gbOrder
            // 
            gbOrder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbOrder.BackColor = Color.White;
            gbOrder.Controls.Add(lblOrderCustomer);
            gbOrder.Controls.Add(_cmbOrderCustomer);
            gbOrder.Controls.Add(lblWeight);
            gbOrder.Controls.Add(_txtWeight);
            gbOrder.Controls.Add(lblLength);
            gbOrder.Controls.Add(_txtLength);
            gbOrder.Controls.Add(lblWidth);
            gbOrder.Controls.Add(_txtWidth);
            gbOrder.Controls.Add(lblHeight);
            gbOrder.Controls.Add(_txtHeight);
            gbOrder.Controls.Add(lblZip);
            gbOrder.Controls.Add(_txtZip);
            gbOrder.Controls.Add(lblService);
            gbOrder.Controls.Add(_cmbService);
            gbOrder.Controls.Add(btnAddPackage);
            gbOrder.Controls.Add(_lvDraft);
            gbOrder.Controls.Add(btnRemovePackage);
            gbOrder.Controls.Add(btnCreateOrder);
            gbOrder.Controls.Add(_chkAutoRelease);
            gbOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbOrder.ForeColor = Color.FromArgb(30, 41, 59);
            gbOrder.Location = new Point(429, 4);
            gbOrder.Name = "gbOrder";
            gbOrder.Size = new Size(685, 315);
            gbOrder.TabIndex = 1;
            gbOrder.TabStop = false;
            gbOrder.Text = "Nuevo pedido y armado de paquetes";
            // 
            // lblOrderCustomer
            // 
            lblOrderCustomer.Font = new Font("Segoe UI", 9F);
            lblOrderCustomer.Location = new Point(14, 30);
            lblOrderCustomer.Name = "lblOrderCustomer";
            lblOrderCustomer.Size = new Size(55, 22);
            lblOrderCustomer.TabIndex = 0;
            lblOrderCustomer.Text = "Cliente";
            // 
            // _cmbOrderCustomer
            // 
            _cmbOrderCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbOrderCustomer.Font = new Font("Segoe UI", 9F);
            _cmbOrderCustomer.Location = new Point(72, 27);
            _cmbOrderCustomer.Name = "_cmbOrderCustomer";
            _cmbOrderCustomer.Size = new Size(270, 23);
            _cmbOrderCustomer.TabIndex = 1;
            _cmbOrderCustomer.SelectedIndexChanged += _cmbOrderCustomer_SelectedIndexChanged;
            // 
            // lblWeight
            // 
            lblWeight.Font = new Font("Segoe UI", 9F);
            lblWeight.Location = new Point(14, 65);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(62, 22);
            lblWeight.TabIndex = 2;
            lblWeight.Text = "Peso (kg)";
            // 
            // _txtWeight
            // 
            _txtWeight.Font = new Font("Segoe UI", 9F);
            _txtWeight.Location = new Point(78, 62);
            _txtWeight.Name = "_txtWeight";
            _txtWeight.Size = new Size(48, 23);
            _txtWeight.TabIndex = 3;
            _txtWeight.Text = "5";
            // 
            // lblLength
            // 
            lblLength.Font = new Font("Segoe UI", 9F);
            lblLength.Location = new Point(134, 65);
            lblLength.Name = "lblLength";
            lblLength.Size = new Size(16, 22);
            lblLength.TabIndex = 4;
            lblLength.Text = "L";
            // 
            // _txtLength
            // 
            _txtLength.Font = new Font("Segoe UI", 9F);
            _txtLength.Location = new Point(152, 62);
            _txtLength.Name = "_txtLength";
            _txtLength.Size = new Size(40, 23);
            _txtLength.TabIndex = 5;
            _txtLength.Text = "30";
            // 
            // lblWidth
            // 
            lblWidth.Font = new Font("Segoe UI", 9F);
            lblWidth.Location = new Point(198, 65);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(22, 22);
            lblWidth.TabIndex = 6;
            lblWidth.Text = "An";
            // 
            // _txtWidth
            // 
            _txtWidth.Font = new Font("Segoe UI", 9F);
            _txtWidth.Location = new Point(222, 62);
            _txtWidth.Name = "_txtWidth";
            _txtWidth.Size = new Size(40, 23);
            _txtWidth.TabIndex = 7;
            _txtWidth.Text = "20";
            // 
            // lblHeight
            // 
            lblHeight.Font = new Font("Segoe UI", 9F);
            lblHeight.Location = new Point(268, 65);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(18, 22);
            lblHeight.TabIndex = 8;
            lblHeight.Text = "Al";
            // 
            // _txtHeight
            // 
            _txtHeight.Font = new Font("Segoe UI", 9F);
            _txtHeight.Location = new Point(288, 62);
            _txtHeight.Name = "_txtHeight";
            _txtHeight.Size = new Size(40, 23);
            _txtHeight.TabIndex = 9;
            _txtHeight.Text = "15";
            // 
            // lblZip
            // 
            lblZip.Font = new Font("Segoe UI", 9F);
            lblZip.Location = new Point(336, 65);
            lblZip.Name = "lblZip";
            lblZip.Size = new Size(30, 22);
            lblZip.TabIndex = 10;
            lblZip.Text = "C.P.";
            // 
            // _txtZip
            // 
            _txtZip.Font = new Font("Segoe UI", 9F);
            _txtZip.Location = new Point(368, 62);
            _txtZip.Name = "_txtZip";
            _txtZip.Size = new Size(60, 23);
            _txtZip.TabIndex = 11;
            _txtZip.Text = "25000";
            // 
            // lblService
            // 
            lblService.Font = new Font("Segoe UI", 9F);
            lblService.Location = new Point(436, 65);
            lblService.Name = "lblService";
            lblService.Size = new Size(52, 22);
            lblService.TabIndex = 12;
            lblService.Text = "Servicio";
            // 
            // _cmbService
            // 
            _cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbService.Font = new Font("Segoe UI", 9F);
            _cmbService.Items.AddRange(new object[] { "Estándar", "Express" });
            _cmbService.Location = new Point(490, 62);
            _cmbService.Name = "_cmbService";
            _cmbService.Size = new Size(86, 23);
            _cmbService.TabIndex = 13;
            // 
            // btnAddPackage
            // 
            btnAddPackage.BackColor = Color.FromArgb(37, 99, 235);
            btnAddPackage.Cursor = Cursors.Hand;
            btnAddPackage.FlatAppearance.BorderSize = 0;
            btnAddPackage.FlatStyle = FlatStyle.Flat;
            btnAddPackage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddPackage.ForeColor = Color.White;
            btnAddPackage.Location = new Point(584, 60);
            btnAddPackage.Name = "btnAddPackage";
            btnAddPackage.Size = new Size(98, 28);
            btnAddPackage.TabIndex = 14;
            btnAddPackage.Text = "+ Paquete";
            btnAddPackage.UseVisualStyleBackColor = false;
            btnAddPackage.Click += btnAddPackage_Click;
            // 
            // _lvDraft
            // 
            _lvDraft.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _lvDraft.BorderStyle = BorderStyle.FixedSingle;
            _lvDraft.Columns.AddRange(new ColumnHeader[] { colDraft1, colDraft2, colDraft3, colDraft4, colDraft5 });
            _lvDraft.Font = new Font("Segoe UI", 9F);
            _lvDraft.FullRowSelect = true;
            _lvDraft.GridLines = true;
            _lvDraft.Location = new Point(14, 96);
            _lvDraft.MultiSelect = false;
            _lvDraft.Name = "_lvDraft";
            _lvDraft.Size = new Size(658, 166);
            _lvDraft.TabIndex = 15;
            _lvDraft.UseCompatibleStateImageBehavior = false;
            _lvDraft.View = View.Details;
            // 
            // colDraft1
            // 
            colDraft1.Text = "Peso (kg)";
            colDraft1.Width = 75;
            // 
            // colDraft2
            // 
            colDraft2.Text = "Dimensiones (cm)";
            colDraft2.Width = 135;
            // 
            // colDraft3
            // 
            colDraft3.Text = "Vol. (m³)";
            colDraft3.Width = 85;
            // 
            // colDraft4
            // 
            colDraft4.Text = "C.P.";
            colDraft4.Width = 195;
            // 
            // colDraft5
            // 
            colDraft5.Text = "Servicio";
            colDraft5.Width = 95;
            // 
            // btnRemovePackage
            // 
            btnRemovePackage.BackColor = Color.FromArgb(241, 245, 249);
            btnRemovePackage.Cursor = Cursors.Hand;
            btnRemovePackage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRemovePackage.FlatStyle = FlatStyle.Flat;
            btnRemovePackage.Font = new Font("Segoe UI", 9F);
            btnRemovePackage.ForeColor = Color.FromArgb(30, 41, 59);
            btnRemovePackage.Location = new Point(14, 270);
            btnRemovePackage.Name = "btnRemovePackage";
            btnRemovePackage.Size = new Size(155, 32);
            btnRemovePackage.TabIndex = 16;
            btnRemovePackage.Text = "Quitar seleccionado";
            btnRemovePackage.UseVisualStyleBackColor = false;
            btnRemovePackage.Click += btnRemovePackage_Click;
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateOrder.BackColor = Color.FromArgb(5, 150, 105);
            btnCreateOrder.Cursor = Cursors.Hand;
            btnCreateOrder.FlatAppearance.BorderSize = 0;
            btnCreateOrder.FlatStyle = FlatStyle.Flat;
            btnCreateOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCreateOrder.ForeColor = Color.White;
            btnCreateOrder.Location = new Point(502, 270);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(170, 32);
            btnCreateOrder.TabIndex = 17;
            btnCreateOrder.Text = "Confirmar y crear pedido";
            btnCreateOrder.UseVisualStyleBackColor = false;
            btnCreateOrder.Click += btnCreateOrder_Click;
            // 
            // _chkAutoRelease
            // 
            _chkAutoRelease.AutoSize = true;
            _chkAutoRelease.Checked = true;
            _chkAutoRelease.CheckState = CheckState.Checked;
            _chkAutoRelease.Font = new Font("Segoe UI", 9F);
            _chkAutoRelease.Location = new Point(362, 29);
            _chkAutoRelease.Name = "_chkAutoRelease";
            _chkAutoRelease.Size = new Size(263, 19);
            _chkAutoRelease.TabIndex = 18;
            _chkAutoRelease.Text = "Liberar automáticamente a cola de despacho";
            // 
            // gbCustomers
            // 
            gbCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gbCustomers.BackColor = Color.White;
            gbCustomers.Controls.Add(_lvCustomers);
            gbCustomers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbCustomers.ForeColor = Color.FromArgb(30, 41, 59);
            gbCustomers.Location = new Point(4, 230);
            gbCustomers.Name = "gbCustomers";
            gbCustomers.Size = new Size(415, 399);
            gbCustomers.TabIndex = 2;
            gbCustomers.TabStop = false;
            gbCustomers.Text = "Directorio de clientes registrados";
            // 
            // _lvCustomers
            // 
            _lvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lvCustomers.BorderStyle = BorderStyle.FixedSingle;
            _lvCustomers.Columns.AddRange(new ColumnHeader[] { colCustomers1, colCustomers2, colCustomers3, colCustomers4, colCustomers5 });
            _lvCustomers.Font = new Font("Segoe UI", 9F);
            _lvCustomers.FullRowSelect = true;
            _lvCustomers.GridLines = true;
            _lvCustomers.Location = new Point(12, 26);
            _lvCustomers.MultiSelect = false;
            _lvCustomers.Name = "_lvCustomers";
            _lvCustomers.Size = new Size(391, 361);
            _lvCustomers.TabIndex = 0;
            _lvCustomers.UseCompatibleStateImageBehavior = false;
            _lvCustomers.View = View.Details;
            // 
            // colCustomers1
            // 
            colCustomers1.Text = "Id";
            colCustomers1.Width = 58;
            // 
            // colCustomers2
            // 
            colCustomers2.Text = "Nombre";
            colCustomers2.Width = 115;
            // 
            // colCustomers3
            // 
            colCustomers3.Text = "Teléfono";
            colCustomers3.Width = 88;
            // 
            // colCustomers4
            // 
            colCustomers4.Text = "Dirección";
            colCustomers4.Width = 120;
            // 
            // colCustomers5
            // 
            colCustomers5.Text = "C.P.";
            // 
            // gbCustomer
            // 
            gbCustomer.BackColor = Color.White;
            gbCustomer.Controls.Add(lblCustomerName);
            gbCustomer.Controls.Add(_txtCustomerName);
            gbCustomer.Controls.Add(lblCustomerPhone);
            gbCustomer.Controls.Add(_txtCustomerPhone);
            gbCustomer.Controls.Add(lblCustomerAddress);
            gbCustomer.Controls.Add(_txtCustomerAddress);
            gbCustomer.Controls.Add(lblCustomerZip);
            gbCustomer.Controls.Add(_cmbCustomerZip);
            gbCustomer.Controls.Add(btnRegisterCustomer);
            gbCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbCustomer.ForeColor = Color.FromArgb(30, 41, 59);
            gbCustomer.Location = new Point(4, 4);
            gbCustomer.Name = "gbCustomer";
            gbCustomer.Size = new Size(415, 218);
            gbCustomer.TabIndex = 3;
            gbCustomer.TabStop = false;
            gbCustomer.Text = "Registro de cliente";
            // 
            // lblCustomerName
            // 
            lblCustomerName.Font = new Font("Segoe UI", 9F);
            lblCustomerName.Location = new Point(14, 30);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(85, 22);
            lblCustomerName.TabIndex = 0;
            lblCustomerName.Text = "Nombre";
            // 
            // _txtCustomerName
            // 
            _txtCustomerName.Font = new Font("Segoe UI", 9F);
            _txtCustomerName.Location = new Point(105, 27);
            _txtCustomerName.Name = "_txtCustomerName";
            _txtCustomerName.Size = new Size(292, 23);
            _txtCustomerName.TabIndex = 1;
            // 
            // lblCustomerPhone
            // 
            lblCustomerPhone.Font = new Font("Segoe UI", 9F);
            lblCustomerPhone.Location = new Point(14, 63);
            lblCustomerPhone.Name = "lblCustomerPhone";
            lblCustomerPhone.Size = new Size(85, 22);
            lblCustomerPhone.TabIndex = 2;
            lblCustomerPhone.Text = "Teléfono";
            // 
            // _txtCustomerPhone
            // 
            _txtCustomerPhone.Font = new Font("Segoe UI", 9F);
            _txtCustomerPhone.Location = new Point(105, 60);
            _txtCustomerPhone.Name = "_txtCustomerPhone";
            _txtCustomerPhone.Size = new Size(292, 23);
            _txtCustomerPhone.TabIndex = 3;
            // 
            // lblCustomerAddress
            // 
            lblCustomerAddress.Font = new Font("Segoe UI", 9F);
            lblCustomerAddress.Location = new Point(14, 96);
            lblCustomerAddress.Name = "lblCustomerAddress";
            lblCustomerAddress.Size = new Size(85, 22);
            lblCustomerAddress.TabIndex = 4;
            lblCustomerAddress.Text = "Dirección";
            // 
            // _txtCustomerAddress
            // 
            _txtCustomerAddress.Font = new Font("Segoe UI", 9F);
            _txtCustomerAddress.Location = new Point(105, 93);
            _txtCustomerAddress.Name = "_txtCustomerAddress";
            _txtCustomerAddress.Size = new Size(292, 23);
            _txtCustomerAddress.TabIndex = 5;
            // 
            // lblCustomerZip
            // 
            lblCustomerZip.Font = new Font("Segoe UI", 9F);
            lblCustomerZip.Location = new Point(14, 129);
            lblCustomerZip.Name = "lblCustomerZip";
            lblCustomerZip.Size = new Size(85, 22);
            lblCustomerZip.TabIndex = 6;
            lblCustomerZip.Text = "Zona (C.P.)";
            // 
            // _cmbCustomerZip
            // 
            _cmbCustomerZip.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCustomerZip.Font = new Font("Segoe UI", 9F);
            _cmbCustomerZip.Location = new Point(105, 126);
            _cmbCustomerZip.Name = "_cmbCustomerZip";
            _cmbCustomerZip.Size = new Size(292, 23);
            _cmbCustomerZip.TabIndex = 7;
            // 
            // btnRegisterCustomer
            // 
            btnRegisterCustomer.BackColor = Color.FromArgb(37, 99, 235);
            btnRegisterCustomer.Cursor = Cursors.Hand;
            btnRegisterCustomer.FlatAppearance.BorderSize = 0;
            btnRegisterCustomer.FlatStyle = FlatStyle.Flat;
            btnRegisterCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegisterCustomer.ForeColor = Color.White;
            btnRegisterCustomer.Location = new Point(105, 166);
            btnRegisterCustomer.Name = "btnRegisterCustomer";
            btnRegisterCustomer.Size = new Size(292, 32);
            btnRegisterCustomer.TabIndex = 8;
            btnRegisterCustomer.Text = "Registrar cliente";
            btnRegisterCustomer.UseVisualStyleBackColor = false;
            btnRegisterCustomer.Click += btnRegisterCustomer_Click;
            // 
            // tabDispatch
            // 
            tabDispatch.BackColor = Color.FromArgb(241, 245, 249);
            tabDispatch.Controls.Add(gbAudit);
            tabDispatch.Controls.Add(gbDispatched);
            tabDispatch.Controls.Add(gbFleetLoad);
            tabDispatch.Controls.Add(gbQueue);
            tabDispatch.Location = new Point(4, 5);
            tabDispatch.Name = "tabDispatch";
            tabDispatch.Size = new Size(1124, 677);
            tabDispatch.TabIndex = 1;
            tabDispatch.Text = "Despacho y Flota";
            // 
            // gbAudit
            // 
            gbAudit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gbAudit.BackColor = Color.White;
            gbAudit.Controls.Add(_lblAuditInfo);
            gbAudit.Controls.Add(_lvAudit);
            gbAudit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbAudit.ForeColor = Color.FromArgb(30, 41, 59);
            gbAudit.Location = new Point(4, 372);
            gbAudit.Name = "gbAudit";
            gbAudit.Size = new Size(560, 306);
            gbAudit.TabIndex = 0;
            gbAudit.TabStop = false;
            gbAudit.Text = "Historial de auditoría (operaciones reversibles)";
            // 
            // _lblAuditInfo
            // 
            _lblAuditInfo.Font = new Font("Segoe UI", 8.5F);
            _lblAuditInfo.ForeColor = Color.FromArgb(100, 116, 139);
            _lblAuditInfo.Location = new Point(14, 24);
            _lblAuditInfo.Name = "_lblAuditInfo";
            _lblAuditInfo.Size = new Size(532, 18);
            _lblAuditInfo.TabIndex = 0;
            // 
            // _lvAudit
            // 
            _lvAudit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lvAudit.BorderStyle = BorderStyle.FixedSingle;
            _lvAudit.Columns.AddRange(new ColumnHeader[] { colAudit1, colAudit2, colAudit3, colAudit4, colAudit5 });
            _lvAudit.Font = new Font("Segoe UI", 9F);
            _lvAudit.FullRowSelect = true;
            _lvAudit.GridLines = true;
            _lvAudit.Location = new Point(14, 46);
            _lvAudit.MultiSelect = false;
            _lvAudit.Name = "_lvAudit";
            _lvAudit.Size = new Size(532, 248);
            _lvAudit.TabIndex = 1;
            _lvAudit.UseCompatibleStateImageBehavior = false;
            _lvAudit.View = View.Details;
            // 
            // colAudit1
            // 
            colAudit1.Text = "#";
            colAudit1.Width = 38;
            // 
            // colAudit2
            // 
            colAudit2.Text = "Hora";
            colAudit2.Width = 70;
            // 
            // colAudit3
            // 
            colAudit3.Text = "Operación";
            colAudit3.Width = 95;
            // 
            // colAudit4
            // 
            colAudit4.Text = "Pedido";
            colAudit4.Width = 75;
            // 
            // colAudit5
            // 
            colAudit5.Text = "Descripción";
            colAudit5.Width = 245;
            // 
            // gbDispatched
            // 
            gbDispatched.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbDispatched.BackColor = Color.White;
            gbDispatched.Controls.Add(_lvDispatched);
            gbDispatched.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbDispatched.ForeColor = Color.FromArgb(30, 41, 59);
            gbDispatched.Location = new Point(574, 302);
            gbDispatched.Name = "gbDispatched";
            gbDispatched.Size = new Size(550, 376);
            gbDispatched.TabIndex = 1;
            gbDispatched.TabStop = false;
            gbDispatched.Text = "Pedidos asignados a unidades en ruta";
            // 
            // _lvDispatched
            // 
            _lvDispatched.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lvDispatched.BorderStyle = BorderStyle.FixedSingle;
            _lvDispatched.Columns.AddRange(new ColumnHeader[] { colDispatched1, colDispatched2, colDispatched3, colDispatched4, colDispatched5, colDispatched6, colDispatched7 });
            _lvDispatched.Font = new Font("Segoe UI", 9F);
            _lvDispatched.FullRowSelect = true;
            _lvDispatched.GridLines = true;
            _lvDispatched.Location = new Point(14, 26);
            _lvDispatched.MultiSelect = false;
            _lvDispatched.Name = "_lvDispatched";
            _lvDispatched.Size = new Size(522, 338);
            _lvDispatched.TabIndex = 0;
            _lvDispatched.UseCompatibleStateImageBehavior = false;
            _lvDispatched.View = View.Details;
            // 
            // colDispatched1
            // 
            colDispatched1.Text = "Pedido";
            colDispatched1.Width = 72;
            // 
            // colDispatched2
            // 
            colDispatched2.Text = "Unidad";
            colDispatched2.Width = 80;
            // 
            // colDispatched3
            // 
            colDispatched3.Text = "Cliente";
            colDispatched3.Width = 110;
            // 
            // colDispatched4
            // 
            colDispatched4.Text = "Peso (kg)";
            colDispatched4.Width = 68;
            // 
            // colDispatched5
            // 
            colDispatched5.Text = "Servicio";
            colDispatched5.Width = 72;
            // 
            // colDispatched6
            // 
            colDispatched6.Text = "Estado";
            colDispatched6.Width = 75;
            // 
            // colDispatched7
            // 
            colDispatched7.Text = "Destino";
            colDispatched7.Width = 110;
            // 
            // gbFleetLoad
            // 
            gbFleetLoad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbFleetLoad.BackColor = Color.White;
            gbFleetLoad.Controls.Add(lblFleetNote);
            gbFleetLoad.Controls.Add(_lvFleet);
            gbFleetLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbFleetLoad.ForeColor = Color.FromArgb(30, 41, 59);
            gbFleetLoad.Location = new Point(574, 4);
            gbFleetLoad.Name = "gbFleetLoad";
            gbFleetLoad.Size = new Size(550, 290);
            gbFleetLoad.TabIndex = 2;
            gbFleetLoad.TabStop = false;
            gbFleetLoad.Text = "Disponibilidad y carga de flota (asignación por mejor ajuste)";
            // 
            // lblFleetNote
            // 
            lblFleetNote.Font = new Font("Segoe UI", 8.5F);
            lblFleetNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblFleetNote.Location = new Point(14, 24);
            lblFleetNote.Name = "lblFleetNote";
            lblFleetNote.Size = new Size(522, 18);
            lblFleetNote.TabIndex = 0;
            lblFleetNote.Text = "Cada pedido se asigna automáticamente a la unidad con menor capacidad libre suficiente.";
            // 
            // _lvFleet
            // 
            _lvFleet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _lvFleet.BorderStyle = BorderStyle.FixedSingle;
            _lvFleet.Columns.AddRange(new ColumnHeader[] { colFleet1, colFleet2, colFleet3, colFleet4, colFleet5, colFleet6, colFleet7 });
            _lvFleet.Font = new Font("Segoe UI", 9F);
            _lvFleet.FullRowSelect = true;
            _lvFleet.GridLines = true;
            _lvFleet.Location = new Point(14, 46);
            _lvFleet.MultiSelect = false;
            _lvFleet.Name = "_lvFleet";
            _lvFleet.Size = new Size(522, 230);
            _lvFleet.TabIndex = 1;
            _lvFleet.UseCompatibleStateImageBehavior = false;
            _lvFleet.View = View.Details;
            // 
            // colFleet1
            // 
            colFleet1.Text = "Placa";
            colFleet1.Width = 72;
            // 
            // colFleet2
            // 
            colFleet2.Text = "Descripción";
            colFleet2.Width = 115;
            // 
            // colFleet3
            // 
            colFleet3.Text = "Cap. kg";
            colFleet3.Width = 64;
            // 
            // colFleet4
            // 
            colFleet4.Text = "Libre kg";
            colFleet4.Width = 64;
            // 
            // colFleet5
            // 
            colFleet5.Text = "Cap. m³";
            colFleet5.Width = 62;
            // 
            // colFleet6
            // 
            colFleet6.Text = "Libre m³";
            colFleet6.Width = 64;
            // 
            // colFleet7
            // 
            colFleet7.Text = "Ped.";
            colFleet7.Width = 44;
            // 
            // gbQueue
            // 
            gbQueue.BackColor = Color.White;
            gbQueue.Controls.Add(_cmbDispatchPolicy);
            gbQueue.Controls.Add(_lblQueueInfo);
            gbQueue.Controls.Add(_lvQueue);
            gbQueue.Controls.Add(btnDispatchNext);
            gbQueue.Controls.Add(btnCancelSelected);
            gbQueue.Controls.Add(btnUndoLast);
            gbQueue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbQueue.ForeColor = Color.FromArgb(30, 41, 59);
            gbQueue.Location = new Point(4, 4);
            gbQueue.Name = "gbQueue";
            gbQueue.Size = new Size(560, 360);
            gbQueue.TabIndex = 3;
            gbQueue.TabStop = false;
            gbQueue.Text = "Cola de prioridad de despacho";
            // 
            // _cmbDispatchPolicy
            // 
            _cmbDispatchPolicy.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbDispatchPolicy.Font = new Font("Segoe UI", 8.5F);
            _cmbDispatchPolicy.Items.AddRange(new object[] { "Regla: Express + Mayor volumen/peso", "Regla: Express + Llegada (FIFO)" });
            _cmbDispatchPolicy.Location = new Point(296, 20);
            _cmbDispatchPolicy.Name = "_cmbDispatchPolicy";
            _cmbDispatchPolicy.Size = new Size(250, 21);
            _cmbDispatchPolicy.TabIndex = 0;
            _cmbDispatchPolicy.SelectedIndexChanged += _cmbDispatchPolicy_SelectedIndexChanged;
            // 
            // _lblQueueInfo
            // 
            _lblQueueInfo.Font = new Font("Segoe UI", 8.5F);
            _lblQueueInfo.ForeColor = Color.FromArgb(100, 116, 139);
            _lblQueueInfo.Location = new Point(14, 24);
            _lblQueueInfo.Name = "_lblQueueInfo";
            _lblQueueInfo.Size = new Size(276, 18);
            _lblQueueInfo.TabIndex = 1;
            // 
            // _lvQueue
            // 
            _lvQueue.BorderStyle = BorderStyle.FixedSingle;
            _lvQueue.Columns.AddRange(new ColumnHeader[] { colQueue1, colQueue2, colQueue3, colQueue4, colQueue5, colQueue6, colQueue7, colQueue8 });
            _lvQueue.Font = new Font("Segoe UI", 9F);
            _lvQueue.FullRowSelect = true;
            _lvQueue.GridLines = true;
            _lvQueue.Location = new Point(14, 46);
            _lvQueue.MultiSelect = false;
            _lvQueue.Name = "_lvQueue";
            _lvQueue.Size = new Size(532, 260);
            _lvQueue.TabIndex = 2;
            _lvQueue.UseCompatibleStateImageBehavior = false;
            _lvQueue.View = View.Details;
            // 
            // colQueue1
            // 
            colQueue1.Text = "#";
            colQueue1.Width = 34;
            // 
            // colQueue2
            // 
            colQueue2.Text = "Pedido";
            colQueue2.Width = 72;
            // 
            // colQueue3
            // 
            colQueue3.Text = "Cliente";
            colQueue3.Width = 110;
            // 
            // colQueue4
            // 
            colQueue4.Text = "Servicio";
            colQueue4.Width = 72;
            // 
            // colQueue5
            // 
            colQueue5.Text = "Paq.";
            colQueue5.Width = 42;
            // 
            // colQueue6
            // 
            colQueue6.Text = "Peso (kg)";
            colQueue6.Width = 62;
            // 
            // colQueue7
            // 
            colQueue7.Text = "Vol. (m³)";
            colQueue7.Width = 62;
            // 
            // colQueue8
            // 
            colQueue8.Text = "Destino";
            colQueue8.Width = 95;
            // 
            // btnDispatchNext
            // 
            btnDispatchNext.BackColor = Color.FromArgb(37, 99, 235);
            btnDispatchNext.Cursor = Cursors.Hand;
            btnDispatchNext.FlatAppearance.BorderSize = 0;
            btnDispatchNext.FlatStyle = FlatStyle.Flat;
            btnDispatchNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDispatchNext.ForeColor = Color.White;
            btnDispatchNext.Location = new Point(14, 316);
            btnDispatchNext.Name = "btnDispatchNext";
            btnDispatchNext.Size = new Size(172, 32);
            btnDispatchNext.TabIndex = 3;
            btnDispatchNext.Text = "Despachar siguiente";
            btnDispatchNext.UseVisualStyleBackColor = false;
            btnDispatchNext.Click += btnDispatchNext_Click;
            // 
            // btnCancelSelected
            // 
            btnCancelSelected.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelSelected.Cursor = Cursors.Hand;
            btnCancelSelected.FlatAppearance.BorderSize = 0;
            btnCancelSelected.FlatStyle = FlatStyle.Flat;
            btnCancelSelected.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelSelected.ForeColor = Color.White;
            btnCancelSelected.Location = new Point(194, 316);
            btnCancelSelected.Name = "btnCancelSelected";
            btnCancelSelected.Size = new Size(160, 32);
            btnCancelSelected.TabIndex = 4;
            btnCancelSelected.Text = "Cancelar selección";
            btnCancelSelected.UseVisualStyleBackColor = false;
            btnCancelSelected.Click += btnCancelSelected_Click;
            // 
            // btnUndoLast
            // 
            btnUndoLast.BackColor = Color.FromArgb(241, 245, 249);
            btnUndoLast.Cursor = Cursors.Hand;
            btnUndoLast.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnUndoLast.FlatStyle = FlatStyle.Flat;
            btnUndoLast.Font = new Font("Segoe UI", 9F);
            btnUndoLast.ForeColor = Color.FromArgb(30, 41, 59);
            btnUndoLast.Location = new Point(362, 316);
            btnUndoLast.Name = "btnUndoLast";
            btnUndoLast.Size = new Size(184, 32);
            btnUndoLast.TabIndex = 5;
            btnUndoLast.Text = "Deshacer última acción";
            btnUndoLast.UseVisualStyleBackColor = false;
            btnUndoLast.Click += btnUndoLast_Click;
            // 
            // tabRoutes
            // 
            tabRoutes.BackColor = Color.FromArgb(241, 245, 249);
            tabRoutes.Controls.Add(gbTrace);
            tabRoutes.Controls.Add(gbDistances);
            tabRoutes.Controls.Add(gbSheet);
            tabRoutes.Controls.Add(gbMap);
            tabRoutes.Controls.Add(gbRoute);
            tabRoutes.Location = new Point(4, 5);
            tabRoutes.Name = "tabRoutes";
            tabRoutes.Size = new Size(1124, 677);
            tabRoutes.TabIndex = 2;
            tabRoutes.Text = "Rutas y Mapa";
            // 
            // gbTrace
            // 
            gbTrace.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbTrace.BackColor = Color.White;
            gbTrace.Controls.Add(_lvTrace);
            gbTrace.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbTrace.ForeColor = Color.FromArgb(30, 41, 59);
            gbTrace.Location = new Point(534, 366);
            gbTrace.Name = "gbTrace";
            gbTrace.Size = new Size(590, 312);
            gbTrace.TabIndex = 0;
            gbTrace.TabStop = false;
            gbTrace.Text = "Traza de exploración de caminos (Dijkstra)";
            // 
            // _lvTrace
            // 
            _lvTrace.BorderStyle = BorderStyle.FixedSingle;
            _lvTrace.Columns.AddRange(new ColumnHeader[] { colTrace1, colTrace2, colTrace3, colTrace4, colTrace5 });
            _lvTrace.Dock = DockStyle.Fill;
            _lvTrace.Font = new Font("Segoe UI", 9F);
            _lvTrace.FullRowSelect = true;
            _lvTrace.GridLines = true;
            _lvTrace.Location = new Point(3, 20);
            _lvTrace.MultiSelect = false;
            _lvTrace.Name = "_lvTrace";
            _lvTrace.Size = new Size(584, 289);
            _lvTrace.TabIndex = 0;
            _lvTrace.UseCompatibleStateImageBehavior = false;
            _lvTrace.View = View.Details;
            // 
            // colTrace1
            // 
            colTrace1.Text = "Paso";
            colTrace1.Width = 45;
            // 
            // colTrace2
            // 
            colTrace2.Text = "Nodo";
            colTrace2.Width = 130;
            // 
            // colTrace3
            // 
            colTrace3.Text = "Dist. km";
            colTrace3.Width = 70;
            // 
            // colTrace4
            // 
            colTrace4.Text = "Aristas evaluadas";
            colTrace4.Width = 190;
            // 
            // colTrace5
            // 
            colTrace5.Text = "Frontera";
            colTrace5.Width = 140;
            // 
            // gbDistances
            // 
            gbDistances.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbDistances.BackColor = Color.White;
            gbDistances.Controls.Add(_lvDistances);
            gbDistances.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbDistances.ForeColor = Color.FromArgb(30, 41, 59);
            gbDistances.Location = new Point(534, 130);
            gbDistances.Name = "gbDistances";
            gbDistances.Size = new Size(590, 228);
            gbDistances.TabIndex = 1;
            gbDistances.TabStop = false;
            gbDistances.Text = "Distancias mínimas desde el origen";
            // 
            // _lvDistances
            // 
            _lvDistances.BorderStyle = BorderStyle.FixedSingle;
            _lvDistances.Columns.AddRange(new ColumnHeader[] { colDist1, colDist2, colDist3, colDist4 });
            _lvDistances.Dock = DockStyle.Fill;
            _lvDistances.Font = new Font("Segoe UI", 9F);
            _lvDistances.FullRowSelect = true;
            _lvDistances.GridLines = true;
            _lvDistances.Location = new Point(3, 20);
            _lvDistances.MultiSelect = false;
            _lvDistances.Name = "_lvDistances";
            _lvDistances.Size = new Size(584, 205);
            _lvDistances.TabIndex = 0;
            _lvDistances.UseCompatibleStateImageBehavior = false;
            _lvDistances.View = View.Details;
            // 
            // colDist1
            // 
            colDist1.Text = "Nodo";
            colDist1.Width = 230;
            // 
            // colDist2
            // 
            colDist2.Text = "Distancia (km)";
            colDist2.Width = 120;
            // 
            // colDist3
            // 
            colDist3.Text = "Nodo previo";
            colDist3.Width = 120;
            // 
            // colDist4
            // 
            colDist4.Text = "En ruta";
            colDist4.Width = 90;
            // 
            // gbSheet
            // 
            gbSheet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gbSheet.BackColor = Color.White;
            gbSheet.Controls.Add(_txtRouteSheet);
            gbSheet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbSheet.ForeColor = Color.FromArgb(30, 41, 59);
            gbSheet.Location = new Point(4, 436);
            gbSheet.Name = "gbSheet";
            gbSheet.Size = new Size(520, 242);
            gbSheet.TabIndex = 2;
            gbSheet.TabStop = false;
            gbSheet.Text = "Hoja de ruta del transportista";
            // 
            // _txtRouteSheet
            // 
            _txtRouteSheet.BackColor = Color.FromArgb(248, 250, 252);
            _txtRouteSheet.BorderStyle = BorderStyle.None;
            _txtRouteSheet.Dock = DockStyle.Fill;
            _txtRouteSheet.Font = new Font("Consolas", 9F);
            _txtRouteSheet.Location = new Point(3, 20);
            _txtRouteSheet.Multiline = true;
            _txtRouteSheet.Name = "_txtRouteSheet";
            _txtRouteSheet.ReadOnly = true;
            _txtRouteSheet.ScrollBars = ScrollBars.Vertical;
            _txtRouteSheet.Size = new Size(514, 219);
            _txtRouteSheet.TabIndex = 0;
            // 
            // gbMap
            // 
            gbMap.BackColor = Color.White;
            gbMap.Controls.Add(_map);
            gbMap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbMap.ForeColor = Color.FromArgb(30, 41, 59);
            gbMap.Location = new Point(4, 130);
            gbMap.Name = "gbMap";
            gbMap.Size = new Size(520, 298);
            gbMap.TabIndex = 3;
            gbMap.TabStop = false;
            gbMap.Text = "Mapa interactivo de la red (ruta óptima resaltada en rojo)";
            // 
            // _map
            // 
            _map.BackColor = Color.White;
            _map.BorderStyle = BorderStyle.FixedSingle;
            _map.Dock = DockStyle.Fill;
            _map.Location = new Point(3, 20);
            _map.Name = "_map";
            _map.Size = new Size(514, 275);
            _map.TabIndex = 0;
            // 
            // gbRoute
            // 
            gbRoute.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbRoute.BackColor = Color.White;
            gbRoute.Controls.Add(lblRouteFrom);
            gbRoute.Controls.Add(_cmbRouteFrom);
            gbRoute.Controls.Add(lblRouteTo);
            gbRoute.Controls.Add(_cmbRouteTo);
            gbRoute.Controls.Add(btnCalculateRoute);
            gbRoute.Controls.Add(lblRouteVehicle);
            gbRoute.Controls.Add(_cmbRouteVehicle);
            gbRoute.Controls.Add(btnDeliveryRoute);
            gbRoute.Controls.Add(btnCompleteDelivery);
            gbRoute.Controls.Add(btnSaveRouteSheet);
            gbRoute.Controls.Add(lblRoadBlock);
            gbRoute.Controls.Add(_cmbRoadBlock);
            gbRoute.Controls.Add(btnToggleRoadBlock);
            gbRoute.Controls.Add(btnUnblockAllRoads);
            gbRoute.Controls.Add(_lblBlockedCount);
            gbRoute.Controls.Add(_lblRouteSummary);
            gbRoute.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbRoute.ForeColor = Color.FromArgb(30, 41, 59);
            gbRoute.Location = new Point(4, 4);
            gbRoute.Name = "gbRoute";
            gbRoute.Size = new Size(1120, 118);
            gbRoute.TabIndex = 4;
            gbRoute.TabStop = false;
            gbRoute.Text = "Planificador de rutas óptimas";
            // 
            // lblRouteFrom
            // 
            lblRouteFrom.Font = new Font("Segoe UI", 9F);
            lblRouteFrom.Location = new Point(14, 28);
            lblRouteFrom.Name = "lblRouteFrom";
            lblRouteFrom.Size = new Size(46, 22);
            lblRouteFrom.TabIndex = 0;
            lblRouteFrom.Text = "Origen";
            // 
            // _cmbRouteFrom
            // 
            _cmbRouteFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRouteFrom.Font = new Font("Segoe UI", 9F);
            _cmbRouteFrom.Location = new Point(62, 25);
            _cmbRouteFrom.Name = "_cmbRouteFrom";
            _cmbRouteFrom.Size = new Size(128, 23);
            _cmbRouteFrom.TabIndex = 1;
            // 
            // lblRouteTo
            // 
            lblRouteTo.Font = new Font("Segoe UI", 9F);
            lblRouteTo.Location = new Point(196, 28);
            lblRouteTo.Name = "lblRouteTo";
            lblRouteTo.Size = new Size(50, 22);
            lblRouteTo.TabIndex = 2;
            lblRouteTo.Text = "Destino";
            // 
            // _cmbRouteTo
            // 
            _cmbRouteTo.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRouteTo.Font = new Font("Segoe UI", 9F);
            _cmbRouteTo.Location = new Point(246, 25);
            _cmbRouteTo.Name = "_cmbRouteTo";
            _cmbRouteTo.Size = new Size(128, 23);
            _cmbRouteTo.TabIndex = 3;
            // 
            // btnCalculateRoute
            // 
            btnCalculateRoute.BackColor = Color.FromArgb(37, 99, 235);
            btnCalculateRoute.Cursor = Cursors.Hand;
            btnCalculateRoute.FlatAppearance.BorderSize = 0;
            btnCalculateRoute.FlatStyle = FlatStyle.Flat;
            btnCalculateRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCalculateRoute.ForeColor = Color.White;
            btnCalculateRoute.Location = new Point(380, 23);
            btnCalculateRoute.Name = "btnCalculateRoute";
            btnCalculateRoute.Size = new Size(134, 28);
            btnCalculateRoute.TabIndex = 4;
            btnCalculateRoute.Text = "Ruta punto a punto";
            btnCalculateRoute.UseVisualStyleBackColor = false;
            btnCalculateRoute.Click += btnCalculateRoute_Click;
            // 
            // lblRouteVehicle
            // 
            lblRouteVehicle.Font = new Font("Segoe UI", 9F);
            lblRouteVehicle.Location = new Point(522, 28);
            lblRouteVehicle.Name = "lblRouteVehicle";
            lblRouteVehicle.Size = new Size(52, 22);
            lblRouteVehicle.TabIndex = 5;
            lblRouteVehicle.Text = "Unidad";
            // 
            // _cmbRouteVehicle
            // 
            _cmbRouteVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRouteVehicle.Font = new Font("Segoe UI", 9F);
            _cmbRouteVehicle.Location = new Point(572, 25);
            _cmbRouteVehicle.Name = "_cmbRouteVehicle";
            _cmbRouteVehicle.Size = new Size(144, 23);
            _cmbRouteVehicle.SelectedIndexChanged += _cmbRouteVehicle_SelectedIndexChanged;
            _cmbRouteVehicle.TabIndex = 6;
            // 
            // btnDeliveryRoute
            // 
            btnDeliveryRoute.BackColor = Color.FromArgb(5, 150, 105);
            btnDeliveryRoute.Cursor = Cursors.Hand;
            btnDeliveryRoute.FlatAppearance.BorderSize = 0;
            btnDeliveryRoute.FlatStyle = FlatStyle.Flat;
            btnDeliveryRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeliveryRoute.ForeColor = Color.White;
            btnDeliveryRoute.Location = new Point(722, 23);
            btnDeliveryRoute.Name = "btnDeliveryRoute";
            btnDeliveryRoute.Size = new Size(134, 28);
            btnDeliveryRoute.TabIndex = 7;
            btnDeliveryRoute.Text = "Ruta de reparto";
            btnDeliveryRoute.UseVisualStyleBackColor = false;
            btnDeliveryRoute.Click += btnDeliveryRoute_Click;
            // 
            // btnCompleteDelivery
            // 
            btnCompleteDelivery.BackColor = Color.FromArgb(13, 148, 136);
            btnCompleteDelivery.Cursor = Cursors.Hand;
            btnCompleteDelivery.Enabled = false;
            btnCompleteDelivery.FlatAppearance.BorderSize = 0;
            btnCompleteDelivery.FlatStyle = FlatStyle.Flat;
            btnCompleteDelivery.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCompleteDelivery.ForeColor = Color.White;
            btnCompleteDelivery.Location = new Point(862, 23);
            btnCompleteDelivery.Name = "btnCompleteDelivery";
            btnCompleteDelivery.Size = new Size(140, 28);
            btnCompleteDelivery.TabIndex = 8;
            btnCompleteDelivery.Text = "Completar entrega";
            btnCompleteDelivery.UseVisualStyleBackColor = false;
            btnCompleteDelivery.Click += btnCompleteDelivery_Click;
            // 
            // btnSaveRouteSheet
            // 
            btnSaveRouteSheet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveRouteSheet.BackColor = Color.FromArgb(241, 245, 249);
            btnSaveRouteSheet.Cursor = Cursors.Hand;
            btnSaveRouteSheet.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSaveRouteSheet.FlatStyle = FlatStyle.Flat;
            btnSaveRouteSheet.Font = new Font("Segoe UI", 9F);
            btnSaveRouteSheet.ForeColor = Color.FromArgb(30, 41, 59);
            btnSaveRouteSheet.Location = new Point(1008, 23);
            btnSaveRouteSheet.Name = "btnSaveRouteSheet";
            btnSaveRouteSheet.Size = new Size(98, 28);
            btnSaveRouteSheet.TabIndex = 8;
            btnSaveRouteSheet.Text = "Guardar hoja";
            btnSaveRouteSheet.UseVisualStyleBackColor = false;
            btnSaveRouteSheet.Click += btnSaveRouteSheet_Click;
            // 
            // lblRoadBlock
            // 
            lblRoadBlock.Font = new Font("Segoe UI", 9F);
            lblRoadBlock.Location = new Point(14, 60);
            lblRoadBlock.Name = "lblRoadBlock";
            lblRoadBlock.Size = new Size(70, 22);
            lblRoadBlock.TabIndex = 9;
            lblRoadBlock.Text = "Cierre vial";
            // 
            // _cmbRoadBlock
            // 
            _cmbRoadBlock.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRoadBlock.Font = new Font("Segoe UI", 9F);
            _cmbRoadBlock.Location = new Point(86, 57);
            _cmbRoadBlock.Name = "_cmbRoadBlock";
            _cmbRoadBlock.Size = new Size(360, 23);
            _cmbRoadBlock.TabIndex = 10;
            _cmbRoadBlock.SelectedIndexChanged += _cmbRoadBlock_SelectedIndexChanged;
            // 
            // btnToggleRoadBlock
            // 
            btnToggleRoadBlock.BackColor = Color.FromArgb(234, 88, 12);
            btnToggleRoadBlock.Cursor = Cursors.Hand;
            btnToggleRoadBlock.Enabled = false;
            btnToggleRoadBlock.FlatAppearance.BorderSize = 0;
            btnToggleRoadBlock.FlatStyle = FlatStyle.Flat;
            btnToggleRoadBlock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnToggleRoadBlock.ForeColor = Color.White;
            btnToggleRoadBlock.Location = new Point(454, 55);
            btnToggleRoadBlock.Name = "btnToggleRoadBlock";
            btnToggleRoadBlock.Size = new Size(150, 27);
            btnToggleRoadBlock.TabIndex = 11;
            btnToggleRoadBlock.Text = "Bloquear tramo";
            btnToggleRoadBlock.UseVisualStyleBackColor = false;
            btnToggleRoadBlock.Click += btnToggleRoadBlock_Click;
            // 
            // btnUnblockAllRoads
            // 
            btnUnblockAllRoads.BackColor = Color.FromArgb(241, 245, 249);
            btnUnblockAllRoads.Cursor = Cursors.Hand;
            btnUnblockAllRoads.Enabled = false;
            btnUnblockAllRoads.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnUnblockAllRoads.FlatStyle = FlatStyle.Flat;
            btnUnblockAllRoads.Font = new Font("Segoe UI", 9F);
            btnUnblockAllRoads.ForeColor = Color.FromArgb(30, 41, 59);
            btnUnblockAllRoads.Location = new Point(612, 55);
            btnUnblockAllRoads.Name = "btnUnblockAllRoads";
            btnUnblockAllRoads.Size = new Size(128, 27);
            btnUnblockAllRoads.TabIndex = 12;
            btnUnblockAllRoads.Text = "Reabrir todas";
            btnUnblockAllRoads.UseVisualStyleBackColor = false;
            btnUnblockAllRoads.Click += btnUnblockAllRoads_Click;
            // 
            // _lblBlockedCount
            // 
            _lblBlockedCount.Font = new Font("Segoe UI", 8.5F);
            _lblBlockedCount.ForeColor = Color.FromArgb(100, 116, 139);
            _lblBlockedCount.Location = new Point(750, 60);
            _lblBlockedCount.Name = "_lblBlockedCount";
            _lblBlockedCount.Size = new Size(354, 20);
            _lblBlockedCount.TabIndex = 13;
            _lblBlockedCount.Text = "Sin tramos bloqueados";
            // 
            // _lblRouteSummary
            // 
            _lblRouteSummary.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblRouteSummary.ForeColor = Color.FromArgb(37, 99, 235);
            _lblRouteSummary.Location = new Point(14, 90);
            _lblRouteSummary.Name = "_lblRouteSummary";
            _lblRouteSummary.Size = new Size(1090, 20);
            _lblRouteSummary.TabIndex = 14;
            _lblRouteSummary.Text = "Elige origen y destino (ruta punto a punto) o una unidad con pedidos a bordo (ruta de reparto).";
            // 
            // tabCatalog
            // 
            tabCatalog.BackColor = Color.FromArgb(241, 245, 249);
            tabCatalog.Controls.Add(subTabsCatalog);
            tabCatalog.Controls.Add(gbSortBatch);
            tabCatalog.Controls.Add(gbIndex);
            tabCatalog.Location = new Point(4, 5);
            tabCatalog.Name = "tabCatalog";
            tabCatalog.Size = new Size(1124, 677);
            tabCatalog.TabIndex = 3;
            tabCatalog.Text = "Inventario y Catálogo";
            // 
            // subTabsCatalog
            // 
            subTabsCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            subTabsCatalog.Controls.Add(subTabInventory);
            subTabsCatalog.Controls.Add(subTabSorted);
            subTabsCatalog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            subTabsCatalog.Location = new Point(424, 4);
            subTabsCatalog.Name = "subTabsCatalog";
            subTabsCatalog.SelectedIndex = 0;
            subTabsCatalog.Size = new Size(700, 674);
            subTabsCatalog.TabIndex = 0;
            // 
            // subTabInventory
            // 
            subTabInventory.BackColor = Color.White;
            subTabInventory.Controls.Add(gbInventory);
            subTabInventory.Location = new Point(4, 26);
            subTabInventory.Name = "subTabInventory";
            subTabInventory.Padding = new Padding(8);
            subTabInventory.Size = new Size(692, 644);
            subTabInventory.TabIndex = 0;
            subTabInventory.Text = "Inventario General";
            // 
            // gbInventory
            // 
            gbInventory.Controls.Add(_lblStructure);
            gbInventory.Controls.Add(_lblInventory);
            gbInventory.Controls.Add(lblFilterStatus);
            gbInventory.Controls.Add(_cmbFilterStatus);
            gbInventory.Controls.Add(lblFilterService);
            gbInventory.Controls.Add(_cmbFilterService);
            gbInventory.Controls.Add(btnClearInventoryFilters);
            gbInventory.Controls.Add(_chkShowDelivered);
            gbInventory.Controls.Add(btnRefreshCatalog);
            gbInventory.Controls.Add(_lvInventory);
            gbInventory.Dock = DockStyle.Fill;
            gbInventory.Location = new Point(8, 8);
            gbInventory.Name = "gbInventory";
            gbInventory.Size = new Size(676, 628);
            gbInventory.TabIndex = 0;
            gbInventory.TabStop = false;
            // 
            // _lblStructure
            // 
            _lblStructure.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblStructure.ForeColor = Color.FromArgb(37, 99, 235);
            _lblStructure.Location = new Point(6, 6);
            _lblStructure.Name = "_lblStructure";
            _lblStructure.Size = new Size(560, 18);
            _lblStructure.TabIndex = 0;
            // 
            // _lblInventory
            // 
            _lblInventory.Font = new Font("Segoe UI", 8.5F);
            _lblInventory.ForeColor = Color.FromArgb(100, 116, 139);
            _lblInventory.Location = new Point(6, 26);
            _lblInventory.Name = "_lblInventory";
            _lblInventory.Size = new Size(420, 18);
            _lblInventory.TabIndex = 1;
            // 
            // lblFilterStatus
            // 
            lblFilterStatus.Font = new Font("Segoe UI", 9F);
            lblFilterStatus.Location = new Point(6, 51);
            lblFilterStatus.Name = "lblFilterStatus";
            lblFilterStatus.Size = new Size(46, 20);
            lblFilterStatus.TabIndex = 2;
            lblFilterStatus.Text = "Estado";
            // 
            // _cmbFilterStatus
            // 
            _cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFilterStatus.Font = new Font("Segoe UI", 9F);
            _cmbFilterStatus.Items.AddRange(new object[] { "Todos", "Recibido", "En cola", "En tránsito", "Entregado", "Cancelado" });
            _cmbFilterStatus.Location = new Point(54, 48);
            _cmbFilterStatus.Name = "_cmbFilterStatus";
            _cmbFilterStatus.Size = new Size(118, 23);
            _cmbFilterStatus.TabIndex = 3;
            _cmbFilterStatus.SelectedIndexChanged += _cmbInventoryFilter_SelectedIndexChanged;
            // 
            // lblFilterService
            // 
            lblFilterService.Font = new Font("Segoe UI", 9F);
            lblFilterService.Location = new Point(184, 51);
            lblFilterService.Name = "lblFilterService";
            lblFilterService.Size = new Size(52, 20);
            lblFilterService.TabIndex = 4;
            lblFilterService.Text = "Servicio";
            // 
            // _cmbFilterService
            // 
            _cmbFilterService.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFilterService.Font = new Font("Segoe UI", 9F);
            _cmbFilterService.Items.AddRange(new object[] { "Todos", "Express", "Estándar" });
            _cmbFilterService.Location = new Point(238, 48);
            _cmbFilterService.Name = "_cmbFilterService";
            _cmbFilterService.Size = new Size(102, 23);
            _cmbFilterService.TabIndex = 5;
            _cmbFilterService.SelectedIndexChanged += _cmbInventoryFilter_SelectedIndexChanged;
            // 
            // btnClearInventoryFilters
            // 
            btnClearInventoryFilters.BackColor = Color.FromArgb(241, 245, 249);
            btnClearInventoryFilters.Cursor = Cursors.Hand;
            btnClearInventoryFilters.Enabled = false;
            btnClearInventoryFilters.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClearInventoryFilters.FlatStyle = FlatStyle.Flat;
            btnClearInventoryFilters.Font = new Font("Segoe UI", 8.5F);
            btnClearInventoryFilters.ForeColor = Color.FromArgb(30, 41, 59);
            btnClearInventoryFilters.Location = new Point(348, 46);
            btnClearInventoryFilters.Name = "btnClearInventoryFilters";
            btnClearInventoryFilters.Size = new Size(108, 26);
            btnClearInventoryFilters.TabIndex = 6;
            btnClearInventoryFilters.Text = "Limpiar filtros";
            btnClearInventoryFilters.UseVisualStyleBackColor = false;
            btnClearInventoryFilters.Click += btnClearInventoryFilters_Click;
            // 
            // _chkShowDelivered
            // 
            _chkShowDelivered.AutoSize = true;
            _chkShowDelivered.Checked = true;
            _chkShowDelivered.CheckState = CheckState.Checked;
            _chkShowDelivered.Font = new Font("Segoe UI", 9F);
            _chkShowDelivered.ForeColor = Color.FromArgb(30, 41, 59);
            _chkShowDelivered.Location = new Point(468, 50);
            _chkShowDelivered.Name = "_chkShowDelivered";
            _chkShowDelivered.Size = new Size(134, 19);
            _chkShowDelivered.TabIndex = 7;
            _chkShowDelivered.Text = "Mostrar entregados";
            _chkShowDelivered.UseVisualStyleBackColor = true;
            _chkShowDelivered.CheckedChanged += _chkShowDelivered_CheckedChanged;
            // 
            // btnRefreshCatalog
            // 
            btnRefreshCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshCatalog.BackColor = Color.FromArgb(241, 245, 249);
            btnRefreshCatalog.Cursor = Cursors.Hand;
            btnRefreshCatalog.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefreshCatalog.FlatStyle = FlatStyle.Flat;
            btnRefreshCatalog.Font = new Font("Segoe UI", 9F);
            btnRefreshCatalog.ForeColor = Color.FromArgb(30, 41, 59);
            btnRefreshCatalog.Location = new Point(568, 10);
            btnRefreshCatalog.Name = "btnRefreshCatalog";
            btnRefreshCatalog.Size = new Size(102, 28);
            btnRefreshCatalog.TabIndex = 2;
            btnRefreshCatalog.Text = "Actualizar";
            btnRefreshCatalog.UseVisualStyleBackColor = false;
            btnRefreshCatalog.Click += btnRefreshCatalog_Click;
            // 
            // _lvInventory
            // 
            _lvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lvInventory.BorderStyle = BorderStyle.FixedSingle;
            _lvInventory.Columns.AddRange(new ColumnHeader[] { colInventory1, colInventory2, colInventory3, colInventory4, colInventory5, colInventory6, colInventory7 });
            _lvInventory.Font = new Font("Segoe UI", 9F);
            _lvInventory.FullRowSelect = true;
            _lvInventory.GridLines = true;
            _lvInventory.Location = new Point(6, 80);
            _lvInventory.MultiSelect = false;
            _lvInventory.Name = "_lvInventory";
            _lvInventory.Size = new Size(664, 542);
            _lvInventory.TabIndex = 7;
            _lvInventory.UseCompatibleStateImageBehavior = false;
            _lvInventory.View = View.Details;
            _lvInventory.SelectedIndexChanged += _lvInventory_SelectedIndexChanged;
            // 
            // colInventory1
            // 
            colInventory1.Text = "Guía";
            colInventory1.Width = 105;
            // 
            // colInventory2
            // 
            colInventory2.Text = "Peso (kg)";
            colInventory2.Width = 72;
            // 
            // colInventory3
            // 
            colInventory3.Text = "C.P. (zona)";
            colInventory3.Width = 140;
            // 
            // colInventory4
            // 
            colInventory4.Text = "Servicio";
            colInventory4.Width = 75;
            // 
            // colInventory5
            // 
            colInventory5.Text = "Estado";
            colInventory5.Width = 85;
            // 
            // colInventory6
            // 
            colInventory6.Text = "Pedido";
            colInventory6.Width = 75;
            // 
            // colInventory7
            // 
            colInventory7.Text = "Ubicación";
            colInventory7.Width = 105;
            // 
            // subTabSorted
            // 
            subTabSorted.BackColor = Color.White;
            subTabSorted.Controls.Add(_lvSortedCatalog);
            subTabSorted.Location = new Point(4, 26);
            subTabSorted.Name = "subTabSorted";
            subTabSorted.Padding = new Padding(8);
            subTabSorted.Size = new Size(692, 644);
            subTabSorted.TabIndex = 1;
            subTabSorted.Text = "Inventario Ordenado";
            // 
            // _lvSortedCatalog
            // 
            _lvSortedCatalog.BorderStyle = BorderStyle.FixedSingle;
            _lvSortedCatalog.Columns.AddRange(new ColumnHeader[] { colSorted1, colSorted2, colSorted3, colSorted4, colSorted5, colSorted6, colSorted7, colSorted8 });
            _lvSortedCatalog.Dock = DockStyle.Fill;
            _lvSortedCatalog.Font = new Font("Segoe UI", 9F);
            _lvSortedCatalog.FullRowSelect = true;
            _lvSortedCatalog.GridLines = true;
            _lvSortedCatalog.Location = new Point(8, 8);
            _lvSortedCatalog.MultiSelect = false;
            _lvSortedCatalog.Name = "_lvSortedCatalog";
            _lvSortedCatalog.Size = new Size(676, 628);
            _lvSortedCatalog.TabIndex = 0;
            _lvSortedCatalog.UseCompatibleStateImageBehavior = false;
            _lvSortedCatalog.View = View.Details;
            _lvSortedCatalog.SelectedIndexChanged += _lvSortedCatalog_SelectedIndexChanged;
            // 
            // colSorted1
            // 
            colSorted1.Text = "#";
            colSorted1.Width = 45;
            // 
            // colSorted2
            // 
            colSorted2.Text = "Guía";
            colSorted2.Width = 105;
            // 
            // colSorted3
            // 
            colSorted3.Text = "Peso (kg)";
            colSorted3.Width = 72;
            // 
            // colSorted4
            // 
            colSorted4.Text = "C.P. (zona)";
            colSorted4.Width = 135;
            // 
            // colSorted5
            // 
            colSorted5.Text = "Servicio";
            colSorted5.Width = 75;
            // 
            // colSorted6
            // 
            colSorted6.Text = "Estado";
            colSorted6.Width = 80;
            // 
            // colSorted7
            // 
            colSorted7.Text = "Pedido";
            colSorted7.Width = 72;
            // 
            // colSorted8
            // 
            colSorted8.Text = "Ubicación";
            colSorted8.Width = 95;
            // 
            // gbSortBatch
            // 
            gbSortBatch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gbSortBatch.BackColor = Color.White;
            gbSortBatch.Controls.Add(lblSortCriterion);
            gbSortBatch.Controls.Add(_cmbSortCriterion);
            gbSortBatch.Controls.Add(lblSortAlgorithm);
            gbSortBatch.Controls.Add(_cmbSortAlgorithm);
            gbSortBatch.Controls.Add(btnSortCatalog);
            gbSortBatch.Controls.Add(_lblSortResult);
            gbSortBatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbSortBatch.ForeColor = Color.FromArgb(30, 41, 59);
            gbSortBatch.Location = new Point(4, 278);
            gbSortBatch.Name = "gbSortBatch";
            gbSortBatch.Size = new Size(410, 400);
            gbSortBatch.TabIndex = 1;
            gbSortBatch.TabStop = false;
            gbSortBatch.Text = "Clasificación y ordenamiento del inventario";
            // 
            // lblSortCriterion
            // 
            lblSortCriterion.Font = new Font("Segoe UI", 9F);
            lblSortCriterion.Location = new Point(14, 30);
            lblSortCriterion.Name = "lblSortCriterion";
            lblSortCriterion.Size = new Size(72, 22);
            lblSortCriterion.TabIndex = 0;
            lblSortCriterion.Text = "Criterio";
            // 
            // _cmbSortCriterion
            // 
            _cmbSortCriterion.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSortCriterion.Font = new Font("Segoe UI", 9F);
            _cmbSortCriterion.Items.AddRange(new object[] { "Peso (ascendente)", "Código postal (ascendente)", "Urgencia (Express primero)" });
            _cmbSortCriterion.Location = new Point(92, 27);
            _cmbSortCriterion.Name = "_cmbSortCriterion";
            _cmbSortCriterion.Size = new Size(304, 23);
            _cmbSortCriterion.TabIndex = 1;
            // 
            // lblSortAlgorithm
            // 
            lblSortAlgorithm.Font = new Font("Segoe UI", 9F);
            lblSortAlgorithm.Location = new Point(14, 64);
            lblSortAlgorithm.Name = "lblSortAlgorithm";
            lblSortAlgorithm.Size = new Size(72, 22);
            lblSortAlgorithm.TabIndex = 2;
            lblSortAlgorithm.Text = "Algoritmo";
            // 
            // _cmbSortAlgorithm
            // 
            _cmbSortAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSortAlgorithm.Font = new Font("Segoe UI", 9F);
            _cmbSortAlgorithm.Items.AddRange(new object[] { "QuickSort", "MergeSort", "HeapSort" });
            _cmbSortAlgorithm.Location = new Point(92, 61);
            _cmbSortAlgorithm.Name = "_cmbSortAlgorithm";
            _cmbSortAlgorithm.Size = new Size(165, 23);
            _cmbSortAlgorithm.TabIndex = 3;
            // 
            // btnSortCatalog
            // 
            btnSortCatalog.BackColor = Color.FromArgb(37, 99, 235);
            btnSortCatalog.Cursor = Cursors.Hand;
            btnSortCatalog.FlatAppearance.BorderSize = 0;
            btnSortCatalog.FlatStyle = FlatStyle.Flat;
            btnSortCatalog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSortCatalog.ForeColor = Color.White;
            btnSortCatalog.Location = new Point(264, 59);
            btnSortCatalog.Name = "btnSortCatalog";
            btnSortCatalog.Size = new Size(132, 28);
            btnSortCatalog.TabIndex = 4;
            btnSortCatalog.Text = "Ordenar catálogo";
            btnSortCatalog.UseVisualStyleBackColor = false;
            btnSortCatalog.Click += btnSortCatalog_Click;
            // 
            // _lblSortResult
            // 
            _lblSortResult.BackColor = Color.FromArgb(248, 250, 252);
            _lblSortResult.BorderStyle = BorderStyle.FixedSingle;
            _lblSortResult.Font = new Font("Segoe UI", 8.5F);
            _lblSortResult.ForeColor = Color.FromArgb(30, 41, 59);
            _lblSortResult.Location = new Point(14, 98);
            _lblSortResult.Name = "_lblSortResult";
            _lblSortResult.Padding = new Padding(6);
            _lblSortResult.Size = new Size(382, 110);
            _lblSortResult.TabIndex = 5;
            _lblSortResult.Text = "Selecciona un criterio y algoritmo para ordenar todo el inventario y visualizarlo en la pestaña «Inventario Ordenado».";
            // 
            // gbIndex
            // 
            gbIndex.BackColor = Color.White;
            gbIndex.Controls.Add(lblIndexKind);
            gbIndex.Controls.Add(_cmbIndexKind);
            gbIndex.Controls.Add(btnApplyIndex);
            gbIndex.Controls.Add(lblSearchGuide);
            gbIndex.Controls.Add(_txtSearchGuide);
            gbIndex.Controls.Add(btnSearch);
            gbIndex.Controls.Add(btnDelete);
            gbIndex.Controls.Add(lblLocation);
            gbIndex.Controls.Add(_txtLocation);
            gbIndex.Controls.Add(btnUpdateLocation);
            gbIndex.Controls.Add(_lblSearchResult);
            gbIndex.Controls.Add(lblDemo);
            gbIndex.Controls.Add(_txtDemoCount);
            gbIndex.Controls.Add(btnGenerateDemo);
            gbIndex.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbIndex.ForeColor = Color.FromArgb(30, 41, 59);
            gbIndex.Location = new Point(4, 4);
            gbIndex.Name = "gbIndex";
            gbIndex.Size = new Size(410, 266);
            gbIndex.TabIndex = 2;
            gbIndex.TabStop = false;
            gbIndex.Text = "Consulta, ubicación y lote de prueba";
            // 
            // lblIndexKind
            // 
            lblIndexKind.Font = new Font("Segoe UI", 9F);
            lblIndexKind.Location = new Point(14, 30);
            lblIndexKind.Name = "lblIndexKind";
            lblIndexKind.Size = new Size(65, 22);
            lblIndexKind.TabIndex = 0;
            lblIndexKind.Text = "Índice";
            // 
            // _cmbIndexKind
            // 
            _cmbIndexKind.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbIndexKind.Font = new Font("Segoe UI", 9F);
            _cmbIndexKind.Items.AddRange(new object[] { "Tabla hash (encadenamiento)", "Árbol binario de búsqueda" });
            _cmbIndexKind.Location = new Point(82, 27);
            _cmbIndexKind.Name = "_cmbIndexKind";
            _cmbIndexKind.Size = new Size(222, 23);
            _cmbIndexKind.TabIndex = 1;
            // 
            // btnApplyIndex
            // 
            btnApplyIndex.BackColor = Color.FromArgb(241, 245, 249);
            btnApplyIndex.Cursor = Cursors.Hand;
            btnApplyIndex.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnApplyIndex.FlatStyle = FlatStyle.Flat;
            btnApplyIndex.Font = new Font("Segoe UI", 9F);
            btnApplyIndex.ForeColor = Color.FromArgb(30, 41, 59);
            btnApplyIndex.Location = new Point(312, 25);
            btnApplyIndex.Name = "btnApplyIndex";
            btnApplyIndex.Size = new Size(84, 28);
            btnApplyIndex.TabIndex = 2;
            btnApplyIndex.Text = "Aplicar";
            btnApplyIndex.UseVisualStyleBackColor = false;
            btnApplyIndex.Click += btnApplyIndex_Click;
            // 
            // lblSearchGuide
            // 
            lblSearchGuide.Font = new Font("Segoe UI", 9F);
            lblSearchGuide.Location = new Point(14, 66);
            lblSearchGuide.Name = "lblSearchGuide";
            lblSearchGuide.Size = new Size(65, 22);
            lblSearchGuide.TabIndex = 3;
            lblSearchGuide.Text = "Guía";
            // 
            // _txtSearchGuide
            // 
            _txtSearchGuide.Font = new Font("Segoe UI", 9F);
            _txtSearchGuide.Location = new Point(82, 63);
            _txtSearchGuide.Name = "_txtSearchGuide";
            _txtSearchGuide.Size = new Size(145, 23);
            _txtSearchGuide.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(234, 61);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(78, 28);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Buscar";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(318, 61);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(78, 28);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Eliminar";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblLocation
            // 
            lblLocation.Font = new Font("Segoe UI", 9F);
            lblLocation.Location = new Point(14, 102);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(65, 22);
            lblLocation.TabIndex = 7;
            lblLocation.Text = "Ubicación";
            // 
            // _txtLocation
            // 
            _txtLocation.Font = new Font("Segoe UI", 9F);
            _txtLocation.Location = new Point(82, 99);
            _txtLocation.Name = "_txtLocation";
            _txtLocation.Size = new Size(165, 23);
            _txtLocation.TabIndex = 8;
            // 
            // btnUpdateLocation
            // 
            btnUpdateLocation.BackColor = Color.FromArgb(241, 245, 249);
            btnUpdateLocation.Cursor = Cursors.Hand;
            btnUpdateLocation.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnUpdateLocation.FlatStyle = FlatStyle.Flat;
            btnUpdateLocation.Font = new Font("Segoe UI", 9F);
            btnUpdateLocation.ForeColor = Color.FromArgb(30, 41, 59);
            btnUpdateLocation.Location = new Point(254, 97);
            btnUpdateLocation.Name = "btnUpdateLocation";
            btnUpdateLocation.Size = new Size(142, 28);
            btnUpdateLocation.TabIndex = 9;
            btnUpdateLocation.Text = "Mover ubicación";
            btnUpdateLocation.UseVisualStyleBackColor = false;
            btnUpdateLocation.Click += btnUpdateLocation_Click;
            // 
            // _lblSearchResult
            // 
            _lblSearchResult.BackColor = Color.FromArgb(248, 250, 252);
            _lblSearchResult.BorderStyle = BorderStyle.FixedSingle;
            _lblSearchResult.Font = new Font("Segoe UI", 8.5F);
            _lblSearchResult.ForeColor = Color.FromArgb(30, 41, 59);
            _lblSearchResult.Location = new Point(14, 136);
            _lblSearchResult.Name = "_lblSearchResult";
            _lblSearchResult.Padding = new Padding(6);
            _lblSearchResult.Size = new Size(382, 66);
            _lblSearchResult.TabIndex = 10;
            _lblSearchResult.Text = "Busca un número de guía para inspeccionar su estado, ubicación y comparaciones realizadas.";
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 9F);
            lblDemo.Location = new Point(14, 222);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(145, 22);
            lblDemo.TabIndex = 20;
            lblDemo.Text = "Generar lote de prueba:";
            // 
            // _txtDemoCount
            // 
            _txtDemoCount.Font = new Font("Segoe UI", 9F);
            _txtDemoCount.Location = new Point(165, 219);
            _txtDemoCount.Name = "_txtDemoCount";
            _txtDemoCount.Size = new Size(90, 23);
            _txtDemoCount.TabIndex = 21;
            _txtDemoCount.Text = "1000";
            // 
            // btnGenerateDemo
            // 
            btnGenerateDemo.BackColor = Color.FromArgb(241, 245, 249);
            btnGenerateDemo.Cursor = Cursors.Hand;
            btnGenerateDemo.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnGenerateDemo.FlatStyle = FlatStyle.Flat;
            btnGenerateDemo.Font = new Font("Segoe UI", 9F);
            btnGenerateDemo.ForeColor = Color.FromArgb(30, 41, 59);
            btnGenerateDemo.Location = new Point(262, 217);
            btnGenerateDemo.Name = "btnGenerateDemo";
            btnGenerateDemo.Size = new Size(134, 28);
            btnGenerateDemo.TabIndex = 22;
            btnGenerateDemo.Text = "Generar lote";
            btnGenerateDemo.UseVisualStyleBackColor = false;
            btnGenerateDemo.Click += btnGenerateDemo_Click;
            // 
            // tabNetwork
            // 
            tabNetwork.BackColor = Color.FromArgb(241, 245, 249);
            tabNetwork.Controls.Add(gbFleetList);
            tabNetwork.Controls.Add(gbNodes);
            tabNetwork.Controls.Add(gbFleetEditor);
            tabNetwork.Controls.Add(gbRoad);
            tabNetwork.Controls.Add(gbNode);
            tabNetwork.Location = new Point(4, 5);
            tabNetwork.Name = "tabNetwork";
            tabNetwork.Size = new Size(1124, 677);
            tabNetwork.TabIndex = 4;
            tabNetwork.Text = "Red y Unidades";
            // 
            // gbFleetList
            // 
            gbFleetList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbFleetList.BackColor = Color.White;
            gbFleetList.Controls.Add(_lvFleetEditor);
            gbFleetList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbFleetList.ForeColor = Color.FromArgb(30, 41, 59);
            gbFleetList.Location = new Point(424, 425);
            gbFleetList.Name = "gbFleetList";
            gbFleetList.Size = new Size(700, 253);
            gbFleetList.TabIndex = 0;
            gbFleetList.TabStop = false;
            gbFleetList.Text = "Unidades registradas en la flota";
            // 
            // _lvFleetEditor
            // 
            _lvFleetEditor.BorderStyle = BorderStyle.FixedSingle;
            _lvFleetEditor.Columns.AddRange(new ColumnHeader[] { colFleetEditor1, colFleetEditor2, colFleetEditor3, colFleetEditor4, colFleetEditor5, colFleetEditor6, colFleetEditor7 });
            _lvFleetEditor.Dock = DockStyle.Fill;
            _lvFleetEditor.Font = new Font("Segoe UI", 9F);
            _lvFleetEditor.FullRowSelect = true;
            _lvFleetEditor.GridLines = true;
            _lvFleetEditor.Location = new Point(3, 20);
            _lvFleetEditor.MultiSelect = false;
            _lvFleetEditor.Name = "_lvFleetEditor";
            _lvFleetEditor.Size = new Size(694, 230);
            _lvFleetEditor.TabIndex = 0;
            _lvFleetEditor.UseCompatibleStateImageBehavior = false;
            _lvFleetEditor.View = View.Details;
            // 
            // colFleetEditor1
            // 
            colFleetEditor1.Text = "Placa";
            colFleetEditor1.Width = 85;
            // 
            // colFleetEditor2
            // 
            colFleetEditor2.Text = "Descripción";
            colFleetEditor2.Width = 175;
            // 
            // colFleetEditor3
            // 
            colFleetEditor3.Text = "Cap. (kg)";
            colFleetEditor3.Width = 82;
            // 
            // colFleetEditor4
            // 
            colFleetEditor4.Text = "Carga (kg)";
            colFleetEditor4.Width = 82;
            // 
            // colFleetEditor5
            // 
            colFleetEditor5.Text = "Cap. (m³)";
            colFleetEditor5.Width = 82;
            // 
            // colFleetEditor6
            // 
            colFleetEditor6.Text = "Vol. (m³)";
            colFleetEditor6.Width = 82;
            // 
            // colFleetEditor7
            // 
            colFleetEditor7.Text = "Pedidos";
            colFleetEditor7.Width = 75;
            // 
            // gbNodes
            // 
            gbNodes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbNodes.BackColor = Color.White;
            gbNodes.Controls.Add(_lblNetworkInfo);
            gbNodes.Controls.Add(_lvNodes);
            gbNodes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbNodes.ForeColor = Color.FromArgb(30, 41, 59);
            gbNodes.Location = new Point(424, 4);
            gbNodes.Name = "gbNodes";
            gbNodes.Size = new Size(700, 413);
            gbNodes.TabIndex = 1;
            gbNodes.TabStop = false;
            gbNodes.Text = "Nodos y conexiones activas de la red";
            // 
            // _lblNetworkInfo
            // 
            _lblNetworkInfo.Font = new Font("Segoe UI", 8.5F);
            _lblNetworkInfo.ForeColor = Color.FromArgb(100, 116, 139);
            _lblNetworkInfo.Location = new Point(14, 24);
            _lblNetworkInfo.Name = "_lblNetworkInfo";
            _lblNetworkInfo.Size = new Size(672, 20);
            _lblNetworkInfo.TabIndex = 0;
            // 
            // _lvNodes
            // 
            _lvNodes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lvNodes.BorderStyle = BorderStyle.FixedSingle;
            _lvNodes.Columns.AddRange(new ColumnHeader[] { colNodes1, colNodes2, colNodes3, colNodes6, colNodes4, colNodes5 });
            _lvNodes.Font = new Font("Segoe UI", 9F);
            _lvNodes.FullRowSelect = true;
            _lvNodes.GridLines = true;
            _lvNodes.Location = new Point(14, 48);
            _lvNodes.MultiSelect = false;
            _lvNodes.Name = "_lvNodes";
            _lvNodes.Size = new Size(672, 352);
            _lvNodes.TabIndex = 1;
            _lvNodes.UseCompatibleStateImageBehavior = false;
            _lvNodes.View = View.Details;
            // 
            // colNodes1
            // 
            colNodes1.Text = "Código";
            colNodes1.Width = 65;
            // 
            // colNodes2
            // 
            colNodes2.Text = "Nombre";
            colNodes2.Width = 140;
            // 
            // colNodes3
            // 
            colNodes3.Text = "Tipo";
            colNodes3.Width = 125;
            // 
            // colNodes6
            // 
            colNodes6.Text = "C.P.";
            colNodes6.Width = 65;
            // 
            // colNodes4
            // 
            colNodes4.Text = "Salidas";
            colNodes4.Width = 55;
            // 
            // colNodes5
            // 
            colNodes5.Text = "Conexiones salientes";
            colNodes5.Width = 215;
            // 
            // gbFleetEditor
            // 
            gbFleetEditor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gbFleetEditor.BackColor = Color.White;
            gbFleetEditor.Controls.Add(lblPlate);
            gbFleetEditor.Controls.Add(_txtPlate);
            gbFleetEditor.Controls.Add(lblVehicleDescription);
            gbFleetEditor.Controls.Add(_txtVehicleDescription);
            gbFleetEditor.Controls.Add(lblVehicleCapacity);
            gbFleetEditor.Controls.Add(_txtVehicleCapacity);
            gbFleetEditor.Controls.Add(lblVehicleVolume);
            gbFleetEditor.Controls.Add(_txtVehicleVolume);
            gbFleetEditor.Controls.Add(btnAddVehicle);
            gbFleetEditor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbFleetEditor.ForeColor = Color.FromArgb(30, 41, 59);
            gbFleetEditor.Location = new Point(4, 425);
            gbFleetEditor.Name = "gbFleetEditor";
            gbFleetEditor.Size = new Size(410, 253);
            gbFleetEditor.TabIndex = 2;
            gbFleetEditor.TabStop = false;
            gbFleetEditor.Text = "Registrar unidad de transporte";
            // 
            // lblPlate
            // 
            lblPlate.Font = new Font("Segoe UI", 9F);
            lblPlate.Location = new Point(14, 32);
            lblPlate.Name = "lblPlate";
            lblPlate.Size = new Size(85, 22);
            lblPlate.TabIndex = 0;
            lblPlate.Text = "Placa";
            // 
            // _txtPlate
            // 
            _txtPlate.Font = new Font("Segoe UI", 9F);
            _txtPlate.Location = new Point(105, 29);
            _txtPlate.Name = "_txtPlate";
            _txtPlate.Size = new Size(288, 23);
            _txtPlate.TabIndex = 1;
            // 
            // lblVehicleDescription
            // 
            lblVehicleDescription.Font = new Font("Segoe UI", 9F);
            lblVehicleDescription.Location = new Point(14, 68);
            lblVehicleDescription.Name = "lblVehicleDescription";
            lblVehicleDescription.Size = new Size(85, 22);
            lblVehicleDescription.TabIndex = 2;
            lblVehicleDescription.Text = "Descripción";
            // 
            // _txtVehicleDescription
            // 
            _txtVehicleDescription.Font = new Font("Segoe UI", 9F);
            _txtVehicleDescription.Location = new Point(105, 65);
            _txtVehicleDescription.Name = "_txtVehicleDescription";
            _txtVehicleDescription.Size = new Size(288, 23);
            _txtVehicleDescription.TabIndex = 3;
            // 
            // lblVehicleCapacity
            // 
            lblVehicleCapacity.Font = new Font("Segoe UI", 9F);
            lblVehicleCapacity.Location = new Point(14, 104);
            lblVehicleCapacity.Name = "lblVehicleCapacity";
            lblVehicleCapacity.Size = new Size(85, 22);
            lblVehicleCapacity.TabIndex = 4;
            lblVehicleCapacity.Text = "Peso (kg)";
            // 
            // _txtVehicleCapacity
            // 
            _txtVehicleCapacity.Font = new Font("Segoe UI", 9F);
            _txtVehicleCapacity.Location = new Point(105, 101);
            _txtVehicleCapacity.Name = "_txtVehicleCapacity";
            _txtVehicleCapacity.Size = new Size(85, 23);
            _txtVehicleCapacity.TabIndex = 5;
            _txtVehicleCapacity.Text = "500";
            // 
            // lblVehicleVolume
            // 
            lblVehicleVolume.Font = new Font("Segoe UI", 9F);
            lblVehicleVolume.Location = new Point(200, 104);
            lblVehicleVolume.Name = "lblVehicleVolume";
            lblVehicleVolume.Size = new Size(92, 22);
            lblVehicleVolume.TabIndex = 6;
            lblVehicleVolume.Text = "Volumen (m³)";
            // 
            // _txtVehicleVolume
            // 
            _txtVehicleVolume.Font = new Font("Segoe UI", 9F);
            _txtVehicleVolume.Location = new Point(298, 101);
            _txtVehicleVolume.Name = "_txtVehicleVolume";
            _txtVehicleVolume.Size = new Size(95, 23);
            _txtVehicleVolume.TabIndex = 7;
            _txtVehicleVolume.Text = "2.5";
            // 
            // btnAddVehicle
            // 
            btnAddVehicle.BackColor = Color.FromArgb(5, 150, 105);
            btnAddVehicle.Cursor = Cursors.Hand;
            btnAddVehicle.FlatAppearance.BorderSize = 0;
            btnAddVehicle.FlatStyle = FlatStyle.Flat;
            btnAddVehicle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddVehicle.ForeColor = Color.White;
            btnAddVehicle.Location = new Point(105, 144);
            btnAddVehicle.Name = "btnAddVehicle";
            btnAddVehicle.Size = new Size(288, 32);
            btnAddVehicle.TabIndex = 8;
            btnAddVehicle.Text = "Agregar vehículo a la flota";
            btnAddVehicle.UseVisualStyleBackColor = false;
            btnAddVehicle.Click += btnAddVehicle_Click;
            // 
            // gbRoad
            // 
            gbRoad.BackColor = Color.White;
            gbRoad.Controls.Add(lblRoadFrom);
            gbRoad.Controls.Add(_cmbRoadFrom);
            gbRoad.Controls.Add(lblRoadTo);
            gbRoad.Controls.Add(_cmbRoadTo);
            gbRoad.Controls.Add(lblRoadKm);
            gbRoad.Controls.Add(_txtRoadKm);
            gbRoad.Controls.Add(_chkBidirectional);
            gbRoad.Controls.Add(btnAddRoad);
            gbRoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbRoad.ForeColor = Color.FromArgb(30, 41, 59);
            gbRoad.Location = new Point(4, 197);
            gbRoad.Name = "gbRoad";
            gbRoad.Size = new Size(410, 220);
            gbRoad.TabIndex = 3;
            gbRoad.TabStop = false;
            gbRoad.Text = "Agregar conexión vial";
            // 
            // lblRoadFrom
            // 
            lblRoadFrom.Font = new Font("Segoe UI", 9F);
            lblRoadFrom.Location = new Point(14, 30);
            lblRoadFrom.Name = "lblRoadFrom";
            lblRoadFrom.Size = new Size(65, 22);
            lblRoadFrom.TabIndex = 0;
            lblRoadFrom.Text = "Desde";
            // 
            // _cmbRoadFrom
            // 
            _cmbRoadFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRoadFrom.Font = new Font("Segoe UI", 9F);
            _cmbRoadFrom.Location = new Point(85, 27);
            _cmbRoadFrom.Name = "_cmbRoadFrom";
            _cmbRoadFrom.Size = new Size(308, 23);
            _cmbRoadFrom.TabIndex = 1;
            // 
            // lblRoadTo
            // 
            lblRoadTo.Font = new Font("Segoe UI", 9F);
            lblRoadTo.Location = new Point(14, 64);
            lblRoadTo.Name = "lblRoadTo";
            lblRoadTo.Size = new Size(65, 22);
            lblRoadTo.TabIndex = 2;
            lblRoadTo.Text = "Hasta";
            // 
            // _cmbRoadTo
            // 
            _cmbRoadTo.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbRoadTo.Font = new Font("Segoe UI", 9F);
            _cmbRoadTo.Location = new Point(85, 61);
            _cmbRoadTo.Name = "_cmbRoadTo";
            _cmbRoadTo.Size = new Size(308, 23);
            _cmbRoadTo.TabIndex = 3;
            // 
            // lblRoadKm
            // 
            lblRoadKm.Font = new Font("Segoe UI", 9F);
            lblRoadKm.Location = new Point(14, 98);
            lblRoadKm.Name = "lblRoadKm";
            lblRoadKm.Size = new Size(85, 22);
            lblRoadKm.TabIndex = 4;
            lblRoadKm.Text = "Distancia (km)";
            // 
            // _txtRoadKm
            // 
            _txtRoadKm.Font = new Font("Segoe UI", 9F);
            _txtRoadKm.Location = new Point(105, 95);
            _txtRoadKm.Name = "_txtRoadKm";
            _txtRoadKm.Size = new Size(90, 23);
            _txtRoadKm.TabIndex = 5;
            _txtRoadKm.Text = "10";
            // 
            // _chkBidirectional
            // 
            _chkBidirectional.AutoSize = true;
            _chkBidirectional.Checked = true;
            _chkBidirectional.CheckState = CheckState.Checked;
            _chkBidirectional.Font = new Font("Segoe UI", 9F);
            _chkBidirectional.Location = new Point(85, 130);
            _chkBidirectional.Name = "_chkBidirectional";
            _chkBidirectional.Size = new Size(159, 19);
            _chkBidirectional.TabIndex = 6;
            _chkBidirectional.Text = "Camino de doble sentido";
            // 
            // btnAddRoad
            // 
            btnAddRoad.BackColor = Color.FromArgb(37, 99, 235);
            btnAddRoad.Cursor = Cursors.Hand;
            btnAddRoad.FlatAppearance.BorderSize = 0;
            btnAddRoad.FlatStyle = FlatStyle.Flat;
            btnAddRoad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddRoad.ForeColor = Color.White;
            btnAddRoad.Location = new Point(85, 168);
            btnAddRoad.Name = "btnAddRoad";
            btnAddRoad.Size = new Size(308, 32);
            btnAddRoad.TabIndex = 7;
            btnAddRoad.Text = "Agregar camino";
            btnAddRoad.UseVisualStyleBackColor = false;
            btnAddRoad.Click += btnAddRoad_Click;
            // 
            // gbNode
            // 
            gbNode.BackColor = Color.White;
            gbNode.Controls.Add(lblNodeName);
            gbNode.Controls.Add(_txtNodeName);
            gbNode.Controls.Add(lblNodeType);
            gbNode.Controls.Add(_cmbNodeType);
            gbNode.Controls.Add(lblNodeZip);
            gbNode.Controls.Add(_txtNodeZip);
            gbNode.Controls.Add(btnAddNode);
            gbNode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbNode.ForeColor = Color.FromArgb(30, 41, 59);
            gbNode.Location = new Point(4, 4);
            gbNode.Name = "gbNode";
            gbNode.Size = new Size(410, 185);
            gbNode.TabIndex = 4;
            gbNode.TabStop = false;
            gbNode.Text = "Agregar nodo de cobertura";
            // 
            // lblNodeName
            // 
            lblNodeName.Font = new Font("Segoe UI", 9F);
            lblNodeName.Location = new Point(14, 30);
            lblNodeName.Name = "lblNodeName";
            lblNodeName.Size = new Size(65, 22);
            lblNodeName.TabIndex = 0;
            lblNodeName.Text = "Nombre";
            // 
            // _txtNodeName
            // 
            _txtNodeName.Font = new Font("Segoe UI", 9F);
            _txtNodeName.Location = new Point(85, 27);
            _txtNodeName.Name = "_txtNodeName";
            _txtNodeName.Size = new Size(308, 23);
            _txtNodeName.TabIndex = 1;
            // 
            // lblNodeType
            // 
            lblNodeType.Font = new Font("Segoe UI", 9F);
            lblNodeType.Location = new Point(14, 64);
            lblNodeType.Name = "lblNodeType";
            lblNodeType.Size = new Size(65, 22);
            lblNodeType.TabIndex = 2;
            lblNodeType.Text = "Tipo";
            // 
            // _cmbNodeType
            // 
            _cmbNodeType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbNodeType.Font = new Font("Segoe UI", 9F);
            _cmbNodeType.Items.AddRange(new object[] { "Almacén central", "Centro de acopio", "Domicilio de entrega" });
            _cmbNodeType.Location = new Point(85, 61);
            _cmbNodeType.Name = "_cmbNodeType";
            _cmbNodeType.Size = new Size(308, 23);
            _cmbNodeType.TabIndex = 3;
            // 
            // lblNodeZip
            // 
            lblNodeZip.Font = new Font("Segoe UI", 9F);
            lblNodeZip.Location = new Point(14, 98);
            lblNodeZip.Name = "lblNodeZip";
            lblNodeZip.Size = new Size(65, 22);
            lblNodeZip.TabIndex = 4;
            lblNodeZip.Text = "C.P.";
            // 
            // _txtNodeZip
            // 
            _txtNodeZip.Font = new Font("Segoe UI", 9F);
            _txtNodeZip.Location = new Point(85, 95);
            _txtNodeZip.Name = "_txtNodeZip";
            _txtNodeZip.Size = new Size(120, 23);
            _txtNodeZip.TabIndex = 5;
            // 
            // btnAddNode
            // 
            btnAddNode.BackColor = Color.FromArgb(37, 99, 235);
            btnAddNode.Cursor = Cursors.Hand;
            btnAddNode.FlatAppearance.BorderSize = 0;
            btnAddNode.FlatStyle = FlatStyle.Flat;
            btnAddNode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddNode.ForeColor = Color.White;
            btnAddNode.Location = new Point(85, 134);
            btnAddNode.Name = "btnAddNode";
            btnAddNode.Size = new Size(308, 32);
            btnAddNode.TabIndex = 6;
            btnAddNode.Text = "Agregar nodo";
            btnAddNode.UseVisualStyleBackColor = false;
            btnAddNode.Click += btnAddNode_Click;
            // 
            // tabSorting
            // 
            tabSorting.BackColor = Color.FromArgb(241, 245, 249);
            tabSorting.Controls.Add(subTabsAnalytics);
            tabSorting.Location = new Point(4, 5);
            tabSorting.Name = "tabSorting";
            tabSorting.Size = new Size(1124, 677);
            tabSorting.TabIndex = 5;
            tabSorting.Text = "Análisis de Rendimiento";
            // 
            // subTabsAnalytics
            // 
            subTabsAnalytics.Controls.Add(subTabSearchBench);
            subTabsAnalytics.Controls.Add(subTabSortBench);
            subTabsAnalytics.Dock = DockStyle.Fill;
            subTabsAnalytics.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            subTabsAnalytics.Location = new Point(0, 0);
            subTabsAnalytics.Name = "subTabsAnalytics";
            subTabsAnalytics.SelectedIndex = 0;
            subTabsAnalytics.Size = new Size(1124, 677);
            subTabsAnalytics.TabIndex = 0;
            // 
            // subTabSearchBench
            // 
            subTabSearchBench.BackColor = Color.FromArgb(241, 245, 249);
            subTabSearchBench.Controls.Add(gbBench);
            subTabSearchBench.Location = new Point(4, 26);
            subTabSearchBench.Name = "subTabSearchBench";
            subTabSearchBench.Padding = new Padding(6);
            subTabSearchBench.Size = new Size(1116, 647);
            subTabSearchBench.TabIndex = 0;
            subTabSearchBench.Text = "Rendimiento de Búsqueda (Secuencial vs ABB vs Hash)";
            // 
            // gbBench
            // 
            gbBench.BackColor = Color.White;
            gbBench.Controls.Add(lblSearches);
            gbBench.Controls.Add(_txtSearches);
            gbBench.Controls.Add(_btnBenchmark);
            gbBench.Controls.Add(_lblBenchmark);
            gbBench.Controls.Add(_lvBenchmark);
            gbBench.Controls.Add(_chart);
            gbBench.Dock = DockStyle.Fill;
            gbBench.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbBench.ForeColor = Color.FromArgb(30, 41, 59);
            gbBench.Location = new Point(6, 6);
            gbBench.Name = "gbBench";
            gbBench.Size = new Size(1104, 635);
            gbBench.TabIndex = 0;
            gbBench.TabStop = false;
            gbBench.Text = "Benchmark de búsqueda por número de guía";
            // 
            // lblSearches
            // 
            lblSearches.Font = new Font("Segoe UI", 9F);
            lblSearches.Location = new Point(14, 32);
            lblSearches.Name = "lblSearches";
            lblSearches.Size = new Size(145, 22);
            lblSearches.TabIndex = 0;
            lblSearches.Text = "Búsquedas por tamaño:";
            // 
            // _txtSearches
            // 
            _txtSearches.Font = new Font("Segoe UI", 9F);
            _txtSearches.Location = new Point(165, 29);
            _txtSearches.Name = "_txtSearches";
            _txtSearches.Size = new Size(80, 23);
            _txtSearches.TabIndex = 1;
            _txtSearches.Text = "2000";
            // 
            // _btnBenchmark
            // 
            _btnBenchmark.BackColor = Color.FromArgb(37, 99, 235);
            _btnBenchmark.Cursor = Cursors.Hand;
            _btnBenchmark.FlatAppearance.BorderSize = 0;
            _btnBenchmark.FlatStyle = FlatStyle.Flat;
            _btnBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _btnBenchmark.ForeColor = Color.White;
            _btnBenchmark.Location = new Point(255, 27);
            _btnBenchmark.Name = "_btnBenchmark";
            _btnBenchmark.Size = new Size(295, 28);
            _btnBenchmark.TabIndex = 2;
            _btnBenchmark.Text = "Ejecutar prueba (10,000 / 50,000 / 100,000)";
            _btnBenchmark.UseVisualStyleBackColor = false;
            _btnBenchmark.Click += _btnBenchmark_Click;
            // 
            // _lblBenchmark
            // 
            _lblBenchmark.Font = new Font("Segoe UI", 8.5F);
            _lblBenchmark.ForeColor = Color.FromArgb(100, 116, 139);
            _lblBenchmark.Location = new Point(14, 62);
            _lblBenchmark.Name = "_lblBenchmark";
            _lblBenchmark.Size = new Size(1080, 20);
            _lblBenchmark.TabIndex = 3;
            _lblBenchmark.Text = "Compara tiempo promedio (µs) y comparaciones de clave en estructuras de búsqueda.";
            // 
            // _lvBenchmark
            // 
            _lvBenchmark.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            _lvBenchmark.BorderStyle = BorderStyle.FixedSingle;
            _lvBenchmark.Columns.AddRange(new ColumnHeader[] { colBenchmark1, colBenchmark2, colBenchmark3, colBenchmark4, colBenchmark5, colBenchmark6, colBenchmark7, colBenchmark8, colBenchmark9, colBenchmark10, colBenchmark11 });
            _lvBenchmark.Font = new Font("Segoe UI", 9F);
            _lvBenchmark.FullRowSelect = true;
            _lvBenchmark.GridLines = true;
            _lvBenchmark.Location = new Point(14, 90);
            _lvBenchmark.MultiSelect = false;
            _lvBenchmark.Name = "_lvBenchmark";
            _lvBenchmark.Size = new Size(476, 534);
            _lvBenchmark.TabIndex = 4;
            _lvBenchmark.UseCompatibleStateImageBehavior = false;
            _lvBenchmark.View = View.Details;
            // 
            // colBenchmark1
            // 
            colBenchmark1.Text = "n";
            colBenchmark1.Width = 58;
            // 
            // colBenchmark2
            // 
            colBenchmark2.Text = "Sec (µs)";
            colBenchmark2.Width = 56;
            // 
            // colBenchmark3
            // 
            colBenchmark3.Text = "ABB (µs)";
            colBenchmark3.Width = 56;
            // 
            // colBenchmark4
            // 
            colBenchmark4.Text = "Hash (µs)";
            colBenchmark4.Width = 58;
            // 
            // colBenchmark5
            // 
            colBenchmark5.Text = "Sec comp";
            colBenchmark5.Width = 58;
            // 
            // colBenchmark6
            // 
            colBenchmark6.Text = "ABB comp";
            colBenchmark6.Width = 56;
            // 
            // colBenchmark7
            // 
            colBenchmark7.Text = "Hash comp";
            colBenchmark7.Width = 58;
            // 
            // colBenchmark8
            // 
            colBenchmark8.Text = "Ins ABB";
            colBenchmark8.Width = 50;
            // 
            // colBenchmark9
            // 
            colBenchmark9.Text = "Ins Hash";
            colBenchmark9.Width = 52;
            // 
            // colBenchmark10
            // 
            colBenchmark10.Text = "Alt ABB";
            colBenchmark10.Width = 48;
            // 
            // colBenchmark11
            // 
            colBenchmark11.Text = "Carga";
            colBenchmark11.Width = 46;
            // 
            // _chart
            // 
            _chart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _chart.BackColor = Color.White;
            _chart.BorderStyle = BorderStyle.FixedSingle;
            _chart.Location = new Point(498, 90);
            _chart.Name = "_chart";
            _chart.Size = new Size(592, 534);
            _chart.TabIndex = 5;
            // 
            // subTabSortBench
            // 
            subTabSortBench.BackColor = Color.FromArgb(241, 245, 249);
            subTabSortBench.Controls.Add(gbSortBench);
            subTabSortBench.Location = new Point(4, 26);
            subTabSortBench.Name = "subTabSortBench";
            subTabSortBench.Padding = new Padding(6);
            subTabSortBench.Size = new Size(1124, 656);
            subTabSortBench.TabIndex = 1;
            subTabSortBench.Text = "Rendimiento de Ordenamiento (QuickSort vs MergeSort vs HeapSort)";
            // 
            // gbSortBench
            // 
            gbSortBench.BackColor = Color.White;
            gbSortBench.Controls.Add(lblSortReps);
            gbSortBench.Controls.Add(_txtSortReps);
            gbSortBench.Controls.Add(btnSortBenchmark);
            gbSortBench.Controls.Add(btnSortExport);
            gbSortBench.Controls.Add(_lblSortBenchmark);
            gbSortBench.Controls.Add(_lvSortBench);
            gbSortBench.Controls.Add(_sortChart);
            gbSortBench.Dock = DockStyle.Fill;
            gbSortBench.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbSortBench.ForeColor = Color.FromArgb(30, 41, 59);
            gbSortBench.Location = new Point(6, 6);
            gbSortBench.Name = "gbSortBench";
            gbSortBench.Size = new Size(1112, 644);
            gbSortBench.TabIndex = 0;
            gbSortBench.TabStop = false;
            gbSortBench.Text = "Benchmark de ordenamiento (usa el criterio elegido en Inventario y Catálogo)";
            // 
            // lblSortReps
            // 
            lblSortReps.Font = new Font("Segoe UI", 9F);
            lblSortReps.Location = new Point(14, 32);
            lblSortReps.Name = "lblSortReps";
            lblSortReps.Size = new Size(85, 22);
            lblSortReps.TabIndex = 0;
            lblSortReps.Text = "Repeticiones:";
            // 
            // _txtSortReps
            // 
            _txtSortReps.Font = new Font("Segoe UI", 9F);
            _txtSortReps.Location = new Point(102, 29);
            _txtSortReps.Name = "_txtSortReps";
            _txtSortReps.Size = new Size(52, 23);
            _txtSortReps.TabIndex = 1;
            _txtSortReps.Text = "5";
            // 
            // btnSortBenchmark
            // 
            btnSortBenchmark.BackColor = Color.FromArgb(37, 99, 235);
            btnSortBenchmark.Cursor = Cursors.Hand;
            btnSortBenchmark.FlatAppearance.BorderSize = 0;
            btnSortBenchmark.FlatStyle = FlatStyle.Flat;
            btnSortBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSortBenchmark.ForeColor = Color.White;
            btnSortBenchmark.Location = new Point(170, 27);
            btnSortBenchmark.Name = "btnSortBenchmark";
            btnSortBenchmark.Size = new Size(295, 28);
            btnSortBenchmark.TabIndex = 3;
            btnSortBenchmark.Text = "Ejecutar prueba (10,000 / 50,000 / 100,000)";
            btnSortBenchmark.UseVisualStyleBackColor = false;
            btnSortBenchmark.Click += btnSortBenchmark_Click;
            // 
            // btnSortExport
            // 
            btnSortExport.BackColor = Color.FromArgb(241, 245, 249);
            btnSortExport.Cursor = Cursors.Hand;
            btnSortExport.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSortExport.FlatStyle = FlatStyle.Flat;
            btnSortExport.Font = new Font("Segoe UI", 9F);
            btnSortExport.ForeColor = Color.FromArgb(30, 41, 59);
            btnSortExport.Location = new Point(475, 27);
            btnSortExport.Name = "btnSortExport";
            btnSortExport.Size = new Size(120, 28);
            btnSortExport.TabIndex = 4;
            btnSortExport.Text = "Exportar CSV";
            btnSortExport.UseVisualStyleBackColor = false;
            btnSortExport.Click += btnSortExport_Click;
            // 
            // _lblSortBenchmark
            // 
            _lblSortBenchmark.Font = new Font("Segoe UI", 8.5F);
            _lblSortBenchmark.ForeColor = Color.FromArgb(100, 116, 139);
            _lblSortBenchmark.Location = new Point(14, 62);
            _lblSortBenchmark.Name = "_lblSortBenchmark";
            _lblSortBenchmark.Size = new Size(1080, 20);
            _lblSortBenchmark.TabIndex = 5;
            _lblSortBenchmark.Text = "Compara tiempo de ejecución (ms), comparaciones y profundidad de pila.";
            // 
            // _lvSortBench
            // 
            _lvSortBench.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            _lvSortBench.BorderStyle = BorderStyle.FixedSingle;
            _lvSortBench.Columns.AddRange(new ColumnHeader[] { colSortBench1, colSortBench2, colSortBench3, colSortBench4, colSortBench5, colSortBench6, colSortBench7, colSortBench8 });
            _lvSortBench.Font = new Font("Segoe UI", 9F);
            _lvSortBench.FullRowSelect = true;
            _lvSortBench.GridLines = true;
            _lvSortBench.Location = new Point(14, 90);
            _lvSortBench.MultiSelect = false;
            _lvSortBench.Name = "_lvSortBench";
            _lvSortBench.Size = new Size(476, 534);
            _lvSortBench.TabIndex = 6;
            _lvSortBench.UseCompatibleStateImageBehavior = false;
            _lvSortBench.View = View.Details;
            // 
            // colSortBench1
            // 
            colSortBench1.Text = "n";
            colSortBench1.Width = 62;
            // 
            // colSortBench2
            // 
            colSortBench2.Text = "Quick (ms)";
            colSortBench2.Width = 62;
            // 
            // colSortBench3
            // 
            colSortBench3.Text = "Merge (ms)";
            colSortBench3.Width = 64;
            // 
            // colSortBench4
            // 
            colSortBench4.Text = "Heap (ms)";
            colSortBench4.Width = 62;
            // 
            // colSortBench5
            // 
            colSortBench5.Text = "Quick comp";
            colSortBench5.Width = 68;
            // 
            // colSortBench6
            // 
            colSortBench6.Text = "Merge comp";
            colSortBench6.Width = 68;
            // 
            // colSortBench7
            // 
            colSortBench7.Text = "Heap comp";
            colSortBench7.Width = 66;
            // 
            // colSortBench8
            // 
            colSortBench8.Text = "Prof. pila";
            colSortBench8.Width = 54;
            // 
            // _sortChart
            // 
            _sortChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _sortChart.BackColor = Color.White;
            _sortChart.BorderStyle = BorderStyle.FixedSingle;
            _sortChart.Location = new Point(498, 90);
            _sortChart.Name = "_sortChart";
            _sortChart.Size = new Size(592, 534);
            _sortChart.TabIndex = 7;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.White;
            statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel });
            statusStrip.Location = new Point(224, 727);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1146, 22);
            statusStrip.TabIndex = 3;
            // 
            // _statusLabel
            // 
            _statusLabel.Font = new Font("Segoe UI", 9F);
            _statusLabel.ForeColor = Color.FromArgb(30, 41, 59);
            _statusLabel.Name = "_statusLabel";
            _statusLabel.Size = new Size(35, 17);
            _statusLabel.Text = "Listo.";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1370, 749);
            Controls.Add(pnlMainHost);
            Controls.Add(statusStrip);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1240, 734);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Logística Pro — Sistema Integral de Operaciones y Enrutamiento";
            pnlSidebar.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlKpiCatalog.ResumeLayout(false);
            pnlKpiFleet.ResumeLayout(false);
            pnlKpiQueue.ResumeLayout(false);
            pnlKpiBuffer.ResumeLayout(false);
            pnlMainHost.ResumeLayout(false);
            tabs.ResumeLayout(false);
            tabReception.ResumeLayout(false);
            gbBuffer.ResumeLayout(false);
            gbBuffer.PerformLayout();
            gbOrder.ResumeLayout(false);
            gbOrder.PerformLayout();
            gbCustomers.ResumeLayout(false);
            gbCustomer.ResumeLayout(false);
            gbCustomer.PerformLayout();
            tabDispatch.ResumeLayout(false);
            gbAudit.ResumeLayout(false);
            gbDispatched.ResumeLayout(false);
            gbFleetLoad.ResumeLayout(false);
            gbQueue.ResumeLayout(false);
            tabRoutes.ResumeLayout(false);
            gbTrace.ResumeLayout(false);
            gbDistances.ResumeLayout(false);
            gbSheet.ResumeLayout(false);
            gbSheet.PerformLayout();
            gbMap.ResumeLayout(false);
            gbRoute.ResumeLayout(false);
            tabCatalog.ResumeLayout(false);
            subTabsCatalog.ResumeLayout(false);
            subTabInventory.ResumeLayout(false);
            gbInventory.ResumeLayout(false);
            subTabSorted.ResumeLayout(false);
            gbSortBatch.ResumeLayout(false);
            gbIndex.ResumeLayout(false);
            gbIndex.PerformLayout();
            tabNetwork.ResumeLayout(false);
            gbFleetList.ResumeLayout(false);
            gbNodes.ResumeLayout(false);
            gbFleetEditor.ResumeLayout(false);
            gbFleetEditor.PerformLayout();
            gbRoad.ResumeLayout(false);
            gbRoad.PerformLayout();
            gbNode.ResumeLayout(false);
            gbNode.PerformLayout();
            tabSorting.ResumeLayout(false);
            subTabsAnalytics.ResumeLayout(false);
            subTabSearchBench.ResumeLayout(false);
            gbBench.ResumeLayout(false);
            gbBench.PerformLayout();
            subTabSortBench.ResumeLayout(false);
            gbSortBench.ResumeLayout(false);
            gbSortBench.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Button navReception;
        private System.Windows.Forms.Button navDispatch;
        private System.Windows.Forms.Button navRoutes;
        private System.Windows.Forms.Button navCatalog;
        private System.Windows.Forms.Button navNetwork;
        private System.Windows.Forms.Button navAnalytics;
        private System.Windows.Forms.Button btnLoadJson;
        private System.Windows.Forms.Label lblSidebarFooter;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label _lblViewTitle;
        private System.Windows.Forms.Label _lblViewSubtitle;
        private System.Windows.Forms.Panel pnlKpiBuffer;
        private System.Windows.Forms.Label lblKpiBufferTitle;
        private System.Windows.Forms.Label _lblKpiBufferValue;
        private System.Windows.Forms.Panel pnlKpiQueue;
        private System.Windows.Forms.Label lblKpiQueueTitle;
        private System.Windows.Forms.Label _lblKpiQueueValue;
        private System.Windows.Forms.Panel pnlKpiFleet;
        private System.Windows.Forms.Label lblKpiFleetTitle;
        private System.Windows.Forms.Label _lblKpiFleetValue;
        private System.Windows.Forms.Panel pnlKpiCatalog;
        private System.Windows.Forms.Label lblKpiCatalogTitle;
        private System.Windows.Forms.Label _lblKpiCatalogValue;

        private System.Windows.Forms.Panel pnlMainHost;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabReception;
        private System.Windows.Forms.GroupBox gbCustomer;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox _txtCustomerName;
        private System.Windows.Forms.Label lblCustomerPhone;
        private System.Windows.Forms.TextBox _txtCustomerPhone;
        private System.Windows.Forms.Label lblCustomerAddress;
        private System.Windows.Forms.Label lblCustomerZip;
        private System.Windows.Forms.TextBox _txtCustomerAddress;
        private System.Windows.Forms.ComboBox _cmbCustomerZip;
        private System.Windows.Forms.Button btnRegisterCustomer;
        private System.Windows.Forms.GroupBox gbCustomers;
        private System.Windows.Forms.ColumnHeader colCustomers1;
        private System.Windows.Forms.ColumnHeader colCustomers2;
        private System.Windows.Forms.ColumnHeader colCustomers3;
        private System.Windows.Forms.ColumnHeader colCustomers4;
        private System.Windows.Forms.ColumnHeader colCustomers5;
        private System.Windows.Forms.ListView _lvCustomers;
        private System.Windows.Forms.GroupBox gbOrder;
        private System.Windows.Forms.Label lblOrderCustomer;
        private System.Windows.Forms.ComboBox _cmbOrderCustomer;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox _txtWeight;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.TextBox _txtLength;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.TextBox _txtWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.TextBox _txtHeight;
        private System.Windows.Forms.Label lblZip;
        private System.Windows.Forms.TextBox _txtZip;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox _cmbService;
        private System.Windows.Forms.ComboBox _cmbDispatchPolicy;
        private System.Windows.Forms.Button btnAddPackage;
        private System.Windows.Forms.ColumnHeader colDraft1;
        private System.Windows.Forms.ColumnHeader colDraft2;
        private System.Windows.Forms.ColumnHeader colDraft3;
        private System.Windows.Forms.ColumnHeader colDraft4;
        private System.Windows.Forms.ColumnHeader colDraft5;
        private System.Windows.Forms.ColumnHeader colDraft6;
        private System.Windows.Forms.ListView _lvDraft;
        private System.Windows.Forms.Button btnRemovePackage;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.CheckBox _chkAutoRelease;
        private System.Windows.Forms.GroupBox gbBuffer;
        private System.Windows.Forms.Label lblBufferKind;
        private System.Windows.Forms.ComboBox _cmbBufferKind;
        private System.Windows.Forms.Label lblBufferCapacity;
        private System.Windows.Forms.TextBox _txtBufferCapacity;
        private System.Windows.Forms.Button btnApplyBuffer;
        private System.Windows.Forms.Button btnReleaseAll;
        private System.Windows.Forms.Label _lblBufferInfo;
        private System.Windows.Forms.ProgressBar _barBuffer;
        private System.Windows.Forms.ColumnHeader colBuffer1;
        private System.Windows.Forms.ColumnHeader colBuffer2;
        private System.Windows.Forms.ColumnHeader colBuffer3;
        private System.Windows.Forms.ColumnHeader colBuffer4;
        private System.Windows.Forms.ColumnHeader colBuffer5;
        private System.Windows.Forms.ColumnHeader colBuffer6;
        private System.Windows.Forms.ColumnHeader colBuffer7;
        private System.Windows.Forms.ColumnHeader colBuffer8;
        private System.Windows.Forms.ListView _lvBuffer;
        private System.Windows.Forms.TabPage tabDispatch;
        private System.Windows.Forms.GroupBox gbQueue;
        private System.Windows.Forms.ColumnHeader colQueue1;
        private System.Windows.Forms.ColumnHeader colQueue2;
        private System.Windows.Forms.ColumnHeader colQueue3;
        private System.Windows.Forms.ColumnHeader colQueue4;
        private System.Windows.Forms.ColumnHeader colQueue5;
        private System.Windows.Forms.ColumnHeader colQueue6;
        private System.Windows.Forms.ColumnHeader colQueue7;
        private System.Windows.Forms.ColumnHeader colQueue8;
        private System.Windows.Forms.ListView _lvQueue;
        private System.Windows.Forms.Button btnDispatchNext;
        private System.Windows.Forms.Button btnCancelSelected;
        private System.Windows.Forms.Button btnUndoLast;
        private System.Windows.Forms.Label _lblQueueInfo;
        private System.Windows.Forms.GroupBox gbFleetLoad;
        private System.Windows.Forms.ColumnHeader colFleet1;
        private System.Windows.Forms.ColumnHeader colFleet2;
        private System.Windows.Forms.ColumnHeader colFleet3;
        private System.Windows.Forms.ColumnHeader colFleet4;
        private System.Windows.Forms.ColumnHeader colFleet5;
        private System.Windows.Forms.ColumnHeader colFleet6;
        private System.Windows.Forms.ColumnHeader colFleet7;
        private System.Windows.Forms.ListView _lvFleet;
        private System.Windows.Forms.Label lblFleetNote;
        private System.Windows.Forms.GroupBox gbDispatched;
        private System.Windows.Forms.ColumnHeader colDispatched1;
        private System.Windows.Forms.ColumnHeader colDispatched2;
        private System.Windows.Forms.ColumnHeader colDispatched3;
        private System.Windows.Forms.ColumnHeader colDispatched4;
        private System.Windows.Forms.ColumnHeader colDispatched5;
        private System.Windows.Forms.ColumnHeader colDispatched6;
        private System.Windows.Forms.ColumnHeader colDispatched7;
        private System.Windows.Forms.ListView _lvDispatched;
        private System.Windows.Forms.GroupBox gbAudit;
        private System.Windows.Forms.ColumnHeader colAudit1;
        private System.Windows.Forms.ColumnHeader colAudit2;
        private System.Windows.Forms.ColumnHeader colAudit3;
        private System.Windows.Forms.ColumnHeader colAudit4;
        private System.Windows.Forms.ColumnHeader colAudit5;
        private System.Windows.Forms.ListView _lvAudit;
        private System.Windows.Forms.Label _lblAuditInfo;
        private System.Windows.Forms.TabPage tabCatalog;
        private System.Windows.Forms.GroupBox gbIndex;
        private System.Windows.Forms.Label lblIndexKind;
        private System.Windows.Forms.ComboBox _cmbIndexKind;
        private System.Windows.Forms.Button btnApplyIndex;
        private System.Windows.Forms.Label lblSearchGuide;
        private System.Windows.Forms.TextBox _txtSearchGuide;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox _txtLocation;
        private System.Windows.Forms.Button btnUpdateLocation;
        private System.Windows.Forms.Label _lblSearchResult;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.TextBox _txtDemoCount;
        private System.Windows.Forms.Button btnGenerateDemo;
        private System.Windows.Forms.TabControl subTabsCatalog;
        private System.Windows.Forms.TabPage subTabInventory;
        private System.Windows.Forms.TabPage subTabSorted;
        private System.Windows.Forms.Label _lblStructure;
        private System.Windows.Forms.GroupBox gbInventory;
        private System.Windows.Forms.ColumnHeader colInventory1;
        private System.Windows.Forms.ColumnHeader colInventory2;
        private System.Windows.Forms.ColumnHeader colInventory3;
        private System.Windows.Forms.ColumnHeader colInventory4;
        private System.Windows.Forms.ColumnHeader colInventory5;
        private System.Windows.Forms.ColumnHeader colInventory6;
        private System.Windows.Forms.ColumnHeader colInventory7;
        private System.Windows.Forms.ListView _lvInventory;
        private System.Windows.Forms.Label _lblInventory;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox _cmbFilterStatus;
        private System.Windows.Forms.Label lblFilterService;
        private System.Windows.Forms.ComboBox _cmbFilterService;
        private System.Windows.Forms.Button btnClearInventoryFilters;
        private System.Windows.Forms.CheckBox _chkShowDelivered;
        private System.Windows.Forms.Button btnRefreshCatalog;
        private System.Windows.Forms.GroupBox gbBench;
        private System.Windows.Forms.Label lblSearches;
        private System.Windows.Forms.TextBox _txtSearches;
        private System.Windows.Forms.Button _btnBenchmark;
        private System.Windows.Forms.Label _lblBenchmark;
        private System.Windows.Forms.ColumnHeader colBenchmark1;
        private System.Windows.Forms.ColumnHeader colBenchmark2;
        private System.Windows.Forms.ColumnHeader colBenchmark3;
        private System.Windows.Forms.ColumnHeader colBenchmark4;
        private System.Windows.Forms.ColumnHeader colBenchmark5;
        private System.Windows.Forms.ColumnHeader colBenchmark6;
        private System.Windows.Forms.ColumnHeader colBenchmark7;
        private System.Windows.Forms.ColumnHeader colBenchmark8;
        private System.Windows.Forms.ColumnHeader colBenchmark9;
        private System.Windows.Forms.ColumnHeader colBenchmark10;
        private System.Windows.Forms.ColumnHeader colBenchmark11;
        private System.Windows.Forms.ListView _lvBenchmark;
        private LogisticsSystem.Forms.BenchmarkChart _chart;
        private System.Windows.Forms.TabPage tabNetwork;
        private System.Windows.Forms.GroupBox gbNode;
        private System.Windows.Forms.Label lblNodeName;
        private System.Windows.Forms.TextBox _txtNodeName;
        private System.Windows.Forms.Label lblNodeType;
        private System.Windows.Forms.Label lblNodeZip;
        private System.Windows.Forms.ComboBox _cmbNodeType;
        private System.Windows.Forms.TextBox _txtNodeZip;
        private System.Windows.Forms.Button btnAddNode;
        private System.Windows.Forms.GroupBox gbRoad;
        private System.Windows.Forms.Label lblRoadFrom;
        private System.Windows.Forms.ComboBox _cmbRoadFrom;
        private System.Windows.Forms.Label lblRoadTo;
        private System.Windows.Forms.ComboBox _cmbRoadTo;
        private System.Windows.Forms.Label lblRoadKm;
        private System.Windows.Forms.TextBox _txtRoadKm;
        private System.Windows.Forms.CheckBox _chkBidirectional;
        private System.Windows.Forms.Button btnAddRoad;
        private System.Windows.Forms.GroupBox gbNodes;
        private System.Windows.Forms.ColumnHeader colNodes1;
        private System.Windows.Forms.ColumnHeader colNodes2;
        private System.Windows.Forms.ColumnHeader colNodes3;
        private System.Windows.Forms.ColumnHeader colNodes4;
        private System.Windows.Forms.ColumnHeader colNodes5;
        private System.Windows.Forms.ColumnHeader colNodes6;
        private System.Windows.Forms.ListView _lvNodes;
        private System.Windows.Forms.Label _lblNetworkInfo;
        private System.Windows.Forms.GroupBox gbFleetEditor;
        private System.Windows.Forms.GroupBox gbFleetList;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox _txtPlate;
        private System.Windows.Forms.Label lblVehicleDescription;
        private System.Windows.Forms.TextBox _txtVehicleDescription;
        private System.Windows.Forms.Label lblVehicleCapacity;
        private System.Windows.Forms.TextBox _txtVehicleCapacity;
        private System.Windows.Forms.Label lblVehicleVolume;
        private System.Windows.Forms.TextBox _txtVehicleVolume;
        private System.Windows.Forms.Button btnAddVehicle;
        private System.Windows.Forms.ColumnHeader colFleetEditor1;
        private System.Windows.Forms.ColumnHeader colFleetEditor2;
        private System.Windows.Forms.ColumnHeader colFleetEditor3;
        private System.Windows.Forms.ColumnHeader colFleetEditor4;
        private System.Windows.Forms.ColumnHeader colFleetEditor5;
        private System.Windows.Forms.ColumnHeader colFleetEditor6;
        private System.Windows.Forms.ColumnHeader colFleetEditor7;
        private System.Windows.Forms.ListView _lvFleetEditor;
        private System.Windows.Forms.TabPage tabRoutes;
        private System.Windows.Forms.GroupBox gbRoute;
        private System.Windows.Forms.Label lblRouteFrom;
        private System.Windows.Forms.ComboBox _cmbRouteFrom;
        private System.Windows.Forms.Label lblRouteTo;
        private System.Windows.Forms.ComboBox _cmbRouteTo;
        private System.Windows.Forms.Label lblRouteVehicle;
        private System.Windows.Forms.ComboBox _cmbRouteVehicle;
        private System.Windows.Forms.Button btnCalculateRoute;
        private System.Windows.Forms.Button btnDeliveryRoute;
        private System.Windows.Forms.Button btnCompleteDelivery;
        private System.Windows.Forms.Button btnSaveRouteSheet;
        private System.Windows.Forms.Label lblRoadBlock;
        private System.Windows.Forms.ComboBox _cmbRoadBlock;
        private System.Windows.Forms.Button btnToggleRoadBlock;
        private System.Windows.Forms.Button btnUnblockAllRoads;
        private System.Windows.Forms.Label _lblBlockedCount;
        private System.Windows.Forms.Label _lblRouteSummary;
        private System.Windows.Forms.GroupBox gbMap;
        private LogisticsSystem.Forms.NetworkMapPanel _map;
        private System.Windows.Forms.GroupBox gbSheet;
        private System.Windows.Forms.TextBox _txtRouteSheet;
        private System.Windows.Forms.GroupBox gbTrace;
        private System.Windows.Forms.ColumnHeader colTrace1;
        private System.Windows.Forms.ColumnHeader colTrace2;
        private System.Windows.Forms.ColumnHeader colTrace3;
        private System.Windows.Forms.ColumnHeader colTrace4;
        private System.Windows.Forms.ColumnHeader colTrace5;
        private System.Windows.Forms.ListView _lvTrace;
        private System.Windows.Forms.GroupBox gbDistances;
        private System.Windows.Forms.ColumnHeader colDist1;
        private System.Windows.Forms.ColumnHeader colDist2;
        private System.Windows.Forms.ColumnHeader colDist3;
        private System.Windows.Forms.ColumnHeader colDist4;
        private System.Windows.Forms.ListView _lvDistances;
        private System.Windows.Forms.TabPage tabSorting;
        private System.Windows.Forms.TabControl subTabsAnalytics;
        private System.Windows.Forms.TabPage subTabSearchBench;
        private System.Windows.Forms.TabPage subTabSortBench;
        private System.Windows.Forms.GroupBox gbSortBatch;
        private System.Windows.Forms.Label lblSortCriterion;
        private System.Windows.Forms.ComboBox _cmbSortCriterion;
        private System.Windows.Forms.Label lblSortAlgorithm;
        private System.Windows.Forms.ComboBox _cmbSortAlgorithm;
        private System.Windows.Forms.Button btnSortCatalog;
        private System.Windows.Forms.Label _lblSortResult;
        private System.Windows.Forms.ColumnHeader colSorted1;
        private System.Windows.Forms.ColumnHeader colSorted2;
        private System.Windows.Forms.ColumnHeader colSorted3;
        private System.Windows.Forms.ColumnHeader colSorted4;
        private System.Windows.Forms.ColumnHeader colSorted5;
        private System.Windows.Forms.ColumnHeader colSorted6;
        private System.Windows.Forms.ColumnHeader colSorted7;
        private System.Windows.Forms.ColumnHeader colSorted8;
        private System.Windows.Forms.ListView _lvSortedCatalog;
        private System.Windows.Forms.GroupBox gbSortBench;
        private System.Windows.Forms.Label lblSortReps;
        private System.Windows.Forms.TextBox _txtSortReps;
        private System.Windows.Forms.Button btnSortBenchmark;
        private System.Windows.Forms.Button btnSortExport;
        private System.Windows.Forms.Label _lblSortBenchmark;
        private System.Windows.Forms.ColumnHeader colSortBench1;
        private System.Windows.Forms.ColumnHeader colSortBench2;
        private System.Windows.Forms.ColumnHeader colSortBench3;
        private System.Windows.Forms.ColumnHeader colSortBench4;
        private System.Windows.Forms.ColumnHeader colSortBench5;
        private System.Windows.Forms.ColumnHeader colSortBench6;
        private System.Windows.Forms.ColumnHeader colSortBench7;
        private System.Windows.Forms.ColumnHeader colSortBench8;
        private System.Windows.Forms.ListView _lvSortBench;
        private LogisticsSystem.Forms.SortBenchmarkChart _sortChart;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel _statusLabel;
    }
}
