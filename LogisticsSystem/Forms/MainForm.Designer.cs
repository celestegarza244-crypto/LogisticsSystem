#nullable disable
namespace LogisticsSystem.Forms
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabReception = new System.Windows.Forms.TabPage();
            this.gbCustomer = new System.Windows.Forms.GroupBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this._txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomerPhone = new System.Windows.Forms.Label();
            this._txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblCustomerAddress = new System.Windows.Forms.Label();
            this.lblCustomerZip = new System.Windows.Forms.Label();
            this._txtCustomerAddress = new System.Windows.Forms.TextBox();
            this._cmbCustomerZip = new System.Windows.Forms.ComboBox();
            this.btnRegisterCustomer = new System.Windows.Forms.Button();
            this.gbCustomers = new System.Windows.Forms.GroupBox();
            this.colCustomers1 = new System.Windows.Forms.ColumnHeader();
            this.colCustomers2 = new System.Windows.Forms.ColumnHeader();
            this.colCustomers3 = new System.Windows.Forms.ColumnHeader();
            this.colCustomers4 = new System.Windows.Forms.ColumnHeader();
            this.colCustomers5 = new System.Windows.Forms.ColumnHeader();
            this._lvCustomers = new System.Windows.Forms.ListView();
            this.gbOrder = new System.Windows.Forms.GroupBox();
            this.lblOrderCustomer = new System.Windows.Forms.Label();
            this._cmbOrderCustomer = new System.Windows.Forms.ComboBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this._txtWeight = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this._txtLength = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this._txtWidth = new System.Windows.Forms.TextBox();
            this.lblHeight = new System.Windows.Forms.Label();
            this._txtHeight = new System.Windows.Forms.TextBox();
            this.lblZip = new System.Windows.Forms.Label();
            this._txtZip = new System.Windows.Forms.TextBox();
            this.lblService = new System.Windows.Forms.Label();
            this._cmbService = new System.Windows.Forms.ComboBox();
            this.btnAddPackage = new System.Windows.Forms.Button();
            this.colDraft1 = new System.Windows.Forms.ColumnHeader();
            this.colDraft2 = new System.Windows.Forms.ColumnHeader();
            this.colDraft3 = new System.Windows.Forms.ColumnHeader();
            this.colDraft4 = new System.Windows.Forms.ColumnHeader();
            this.colDraft5 = new System.Windows.Forms.ColumnHeader();
            this.colDraft6 = new System.Windows.Forms.ColumnHeader();
            this._lvDraft = new System.Windows.Forms.ListView();
            this.btnRemovePackage = new System.Windows.Forms.Button();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this._chkAutoRelease = new System.Windows.Forms.CheckBox();
            this.gbBuffer = new System.Windows.Forms.GroupBox();
            this.lblBufferKind = new System.Windows.Forms.Label();
            this._cmbBufferKind = new System.Windows.Forms.ComboBox();
            this.lblBufferCapacity = new System.Windows.Forms.Label();
            this._txtBufferCapacity = new System.Windows.Forms.TextBox();
            this.btnApplyBuffer = new System.Windows.Forms.Button();
            this.btnReleaseAll = new System.Windows.Forms.Button();
            this._lblBufferInfo = new System.Windows.Forms.Label();
            this._barBuffer = new System.Windows.Forms.ProgressBar();
            this.colBuffer1 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer2 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer3 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer4 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer5 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer6 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer7 = new System.Windows.Forms.ColumnHeader();
            this.colBuffer8 = new System.Windows.Forms.ColumnHeader();
            this._lvBuffer = new System.Windows.Forms.ListView();
            this.tabDispatch = new System.Windows.Forms.TabPage();
            this.gbQueue = new System.Windows.Forms.GroupBox();
            this.colQueue1 = new System.Windows.Forms.ColumnHeader();
            this.colQueue2 = new System.Windows.Forms.ColumnHeader();
            this.colQueue3 = new System.Windows.Forms.ColumnHeader();
            this.colQueue4 = new System.Windows.Forms.ColumnHeader();
            this.colQueue5 = new System.Windows.Forms.ColumnHeader();
            this.colQueue6 = new System.Windows.Forms.ColumnHeader();
            this.colQueue7 = new System.Windows.Forms.ColumnHeader();
            this.colQueue8 = new System.Windows.Forms.ColumnHeader();
            this._lvQueue = new System.Windows.Forms.ListView();
            this.btnDispatchNext = new System.Windows.Forms.Button();
            this.btnCancelSelected = new System.Windows.Forms.Button();
            this.btnUndoLast = new System.Windows.Forms.Button();
            this._lblQueueInfo = new System.Windows.Forms.Label();
            this.gbFleetLoad = new System.Windows.Forms.GroupBox();
            this.colFleet1 = new System.Windows.Forms.ColumnHeader();
            this.colFleet2 = new System.Windows.Forms.ColumnHeader();
            this.colFleet3 = new System.Windows.Forms.ColumnHeader();
            this.colFleet4 = new System.Windows.Forms.ColumnHeader();
            this.colFleet5 = new System.Windows.Forms.ColumnHeader();
            this.colFleet6 = new System.Windows.Forms.ColumnHeader();
            this._lvFleet = new System.Windows.Forms.ListView();
            this.lblFleetNote = new System.Windows.Forms.Label();
            this.gbDispatched = new System.Windows.Forms.GroupBox();
            this.colDispatched1 = new System.Windows.Forms.ColumnHeader();
            this.colDispatched2 = new System.Windows.Forms.ColumnHeader();
            this.colDispatched3 = new System.Windows.Forms.ColumnHeader();
            this.colDispatched4 = new System.Windows.Forms.ColumnHeader();
            this.colDispatched5 = new System.Windows.Forms.ColumnHeader();
            this.colDispatched6 = new System.Windows.Forms.ColumnHeader();
            this.colDispatched7 = new System.Windows.Forms.ColumnHeader();
            this._lvDispatched = new System.Windows.Forms.ListView();
            this.btnMarkDelivered = new System.Windows.Forms.Button();
            this.gbAudit = new System.Windows.Forms.GroupBox();
            this.colAudit1 = new System.Windows.Forms.ColumnHeader();
            this.colAudit2 = new System.Windows.Forms.ColumnHeader();
            this.colAudit3 = new System.Windows.Forms.ColumnHeader();
            this.colAudit4 = new System.Windows.Forms.ColumnHeader();
            this.colAudit5 = new System.Windows.Forms.ColumnHeader();
            this._lvAudit = new System.Windows.Forms.ListView();
            this._lblAuditInfo = new System.Windows.Forms.Label();
            this.tabCatalog = new System.Windows.Forms.TabPage();
            this.gbIndex = new System.Windows.Forms.GroupBox();
            this.lblIndexKind = new System.Windows.Forms.Label();
            this._cmbIndexKind = new System.Windows.Forms.ComboBox();
            this.btnApplyIndex = new System.Windows.Forms.Button();
            this.lblSearchGuide = new System.Windows.Forms.Label();
            this._txtSearchGuide = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblLocation = new System.Windows.Forms.Label();
            this._txtLocation = new System.Windows.Forms.TextBox();
            this.btnUpdateLocation = new System.Windows.Forms.Button();
            this._lblSearchResult = new System.Windows.Forms.Label();
            this.lblManualHint = new System.Windows.Forms.Label();
            this.lblManualGuide = new System.Windows.Forms.Label();
            this._txtManualGuide = new System.Windows.Forms.TextBox();
            this.lblManualKg = new System.Windows.Forms.Label();
            this._txtManualWeight = new System.Windows.Forms.TextBox();
            this.lblManualZip = new System.Windows.Forms.Label();
            this._txtManualZip = new System.Windows.Forms.TextBox();
            this._cmbManualService = new System.Windows.Forms.ComboBox();
            this.btnInsertManual = new System.Windows.Forms.Button();
            this.lblDemo = new System.Windows.Forms.Label();
            this._txtDemoCount = new System.Windows.Forms.TextBox();
            this.btnGenerateDemo = new System.Windows.Forms.Button();
            this._lblStructure = new System.Windows.Forms.Label();
            this.gbInventory = new System.Windows.Forms.GroupBox();
            this.colInventory1 = new System.Windows.Forms.ColumnHeader();
            this.colInventory2 = new System.Windows.Forms.ColumnHeader();
            this.colInventory3 = new System.Windows.Forms.ColumnHeader();
            this.colInventory4 = new System.Windows.Forms.ColumnHeader();
            this.colInventory5 = new System.Windows.Forms.ColumnHeader();
            this.colInventory6 = new System.Windows.Forms.ColumnHeader();
            this.colInventory7 = new System.Windows.Forms.ColumnHeader();
            this._lvInventory = new System.Windows.Forms.ListView();
            this._lblInventory = new System.Windows.Forms.Label();
            this.btnRefreshCatalog = new System.Windows.Forms.Button();
            this.gbBench = new System.Windows.Forms.GroupBox();
            this.lblSearches = new System.Windows.Forms.Label();
            this._txtSearches = new System.Windows.Forms.TextBox();
            this._btnBenchmark = new System.Windows.Forms.Button();
            this._lblBenchmark = new System.Windows.Forms.Label();
            this.colBenchmark1 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark2 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark3 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark4 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark5 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark6 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark7 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark8 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark9 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark10 = new System.Windows.Forms.ColumnHeader();
            this.colBenchmark11 = new System.Windows.Forms.ColumnHeader();
            this._lvBenchmark = new System.Windows.Forms.ListView();
            this._chart = new LogisticsSystem.Forms.BenchmarkChart();
            this.tabNetwork = new System.Windows.Forms.TabPage();
            this.gbNode = new System.Windows.Forms.GroupBox();
            this.lblNodeName = new System.Windows.Forms.Label();
            this._txtNodeName = new System.Windows.Forms.TextBox();
            this.lblNodeType = new System.Windows.Forms.Label();
            this.lblNodeZip = new System.Windows.Forms.Label();
            this._cmbNodeType = new System.Windows.Forms.ComboBox();
            this._txtNodeZip = new System.Windows.Forms.TextBox();
            this.btnAddNode = new System.Windows.Forms.Button();
            this.gbRoad = new System.Windows.Forms.GroupBox();
            this.lblRoadFrom = new System.Windows.Forms.Label();
            this._cmbRoadFrom = new System.Windows.Forms.ComboBox();
            this.lblRoadTo = new System.Windows.Forms.Label();
            this._cmbRoadTo = new System.Windows.Forms.ComboBox();
            this.lblRoadKm = new System.Windows.Forms.Label();
            this._txtRoadKm = new System.Windows.Forms.TextBox();
            this._chkBidirectional = new System.Windows.Forms.CheckBox();
            this.btnAddRoad = new System.Windows.Forms.Button();
            this.gbNodes = new System.Windows.Forms.GroupBox();
            this.colNodes1 = new System.Windows.Forms.ColumnHeader();
            this.colNodes2 = new System.Windows.Forms.ColumnHeader();
            this.colNodes3 = new System.Windows.Forms.ColumnHeader();
            this.colNodes4 = new System.Windows.Forms.ColumnHeader();
            this.colNodes5 = new System.Windows.Forms.ColumnHeader();
            this.colNodes6 = new System.Windows.Forms.ColumnHeader();
            this._lvNodes = new System.Windows.Forms.ListView();
            this._lblNetworkInfo = new System.Windows.Forms.Label();
            this.gbFleetEditor = new System.Windows.Forms.GroupBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this._txtPlate = new System.Windows.Forms.TextBox();
            this.lblVehicleDescription = new System.Windows.Forms.Label();
            this._txtVehicleDescription = new System.Windows.Forms.TextBox();
            this.lblVehicleCapacity = new System.Windows.Forms.Label();
            this._txtVehicleCapacity = new System.Windows.Forms.TextBox();
            this.btnAddVehicle = new System.Windows.Forms.Button();
            this.colFleetEditor1 = new System.Windows.Forms.ColumnHeader();
            this.colFleetEditor2 = new System.Windows.Forms.ColumnHeader();
            this.colFleetEditor3 = new System.Windows.Forms.ColumnHeader();
            this.colFleetEditor4 = new System.Windows.Forms.ColumnHeader();
            this.colFleetEditor5 = new System.Windows.Forms.ColumnHeader();
            this._lvFleetEditor = new System.Windows.Forms.ListView();
            this.tabRoutes = new System.Windows.Forms.TabPage();
            this.gbRoute = new System.Windows.Forms.GroupBox();
            this.lblRouteFrom = new System.Windows.Forms.Label();
            this._cmbRouteFrom = new System.Windows.Forms.ComboBox();
            this.lblRouteTo = new System.Windows.Forms.Label();
            this._cmbRouteTo = new System.Windows.Forms.ComboBox();
            this.lblRouteVehicle = new System.Windows.Forms.Label();
            this._cmbRouteVehicle = new System.Windows.Forms.ComboBox();
            this.btnCalculateRoute = new System.Windows.Forms.Button();
            this.btnDeliveryRoute = new System.Windows.Forms.Button();
            this.btnSaveRouteSheet = new System.Windows.Forms.Button();
            this._lblRouteSummary = new System.Windows.Forms.Label();
            this.gbMap = new System.Windows.Forms.GroupBox();
            this._map = new LogisticsSystem.Forms.NetworkMapPanel();
            this.gbSheet = new System.Windows.Forms.GroupBox();
            this._txtRouteSheet = new System.Windows.Forms.TextBox();
            this.gbTrace = new System.Windows.Forms.GroupBox();
            this.colTrace1 = new System.Windows.Forms.ColumnHeader();
            this.colTrace2 = new System.Windows.Forms.ColumnHeader();
            this.colTrace3 = new System.Windows.Forms.ColumnHeader();
            this.colTrace4 = new System.Windows.Forms.ColumnHeader();
            this.colTrace5 = new System.Windows.Forms.ColumnHeader();
            this._lvTrace = new System.Windows.Forms.ListView();
            this.gbDistances = new System.Windows.Forms.GroupBox();
            this.colDist1 = new System.Windows.Forms.ColumnHeader();
            this.colDist2 = new System.Windows.Forms.ColumnHeader();
            this.colDist3 = new System.Windows.Forms.ColumnHeader();
            this.colDist4 = new System.Windows.Forms.ColumnHeader();
            this._lvDistances = new System.Windows.Forms.ListView();
            this.tabSorting = new System.Windows.Forms.TabPage();
            this.gbSortBatch = new System.Windows.Forms.GroupBox();
            this.lblSortCriterion = new System.Windows.Forms.Label();
            this._cmbSortCriterion = new System.Windows.Forms.ComboBox();
            this.lblSortAlgorithm = new System.Windows.Forms.Label();
            this._cmbSortAlgorithm = new System.Windows.Forms.ComboBox();
            this.btnSortCatalog = new System.Windows.Forms.Button();
            this._lblSortResult = new System.Windows.Forms.Label();
            this.colSorted1 = new System.Windows.Forms.ColumnHeader();
            this.colSorted2 = new System.Windows.Forms.ColumnHeader();
            this.colSorted3 = new System.Windows.Forms.ColumnHeader();
            this.colSorted4 = new System.Windows.Forms.ColumnHeader();
            this.colSorted5 = new System.Windows.Forms.ColumnHeader();
            this.colSorted6 = new System.Windows.Forms.ColumnHeader();
            this.colSorted7 = new System.Windows.Forms.ColumnHeader();
            this.colSorted8 = new System.Windows.Forms.ColumnHeader();
            this._lvSortedCatalog = new System.Windows.Forms.ListView();
            this.gbSortBench = new System.Windows.Forms.GroupBox();
            this.lblSortReps = new System.Windows.Forms.Label();
            this._txtSortReps = new System.Windows.Forms.TextBox();
            this._chkSortQuadratic = new System.Windows.Forms.CheckBox();
            this.btnSortBenchmark = new System.Windows.Forms.Button();
            this.btnSortExport = new System.Windows.Forms.Button();
            this._lblSortBenchmark = new System.Windows.Forms.Label();
            this.colSortBench1 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench2 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench3 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench4 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench5 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench6 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench7 = new System.Windows.Forms.ColumnHeader();
            this.colSortBench8 = new System.Windows.Forms.ColumnHeader();
            this._lvSortBench = new System.Windows.Forms.ListView();
            this._sortChart = new LogisticsSystem.Forms.SortBenchmarkChart();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this._statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabs.SuspendLayout();
            this.tabReception.SuspendLayout();
            this.gbCustomer.SuspendLayout();
            this.gbCustomers.SuspendLayout();
            this.gbOrder.SuspendLayout();
            this.gbBuffer.SuspendLayout();
            this.tabDispatch.SuspendLayout();
            this.gbQueue.SuspendLayout();
            this.gbFleetLoad.SuspendLayout();
            this.gbDispatched.SuspendLayout();
            this.gbAudit.SuspendLayout();
            this.tabCatalog.SuspendLayout();
            this.gbIndex.SuspendLayout();
            this.gbInventory.SuspendLayout();
            this.gbBench.SuspendLayout();
            this.tabNetwork.SuspendLayout();
            this.gbNode.SuspendLayout();
            this.gbRoad.SuspendLayout();
            this.gbNodes.SuspendLayout();
            this.gbFleetEditor.SuspendLayout();
            this.tabRoutes.SuspendLayout();
            this.gbRoute.SuspendLayout();
            this.gbMap.SuspendLayout();
            this.gbSheet.SuspendLayout();
            this.gbTrace.SuspendLayout();
            this.gbDistances.SuspendLayout();
            this.tabSorting.SuspendLayout();
            this.gbSortBatch.SuspendLayout();
            this.gbSortBench.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabReception);
            this.tabs.Controls.Add(this.tabDispatch);
            this.tabs.Controls.Add(this.tabCatalog);
            this.tabs.Controls.Add(this.tabNetwork);
            this.tabs.Controls.Add(this.tabRoutes);
            this.tabs.Controls.Add(this.tabSorting);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.SelectedIndex = 0;
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(1190, 712);
            this.tabs.TabIndex = 0;
            // 
            // tabReception
            // 
            this.tabReception.Controls.Add(this.gbCustomer);
            this.tabReception.Controls.Add(this.gbCustomers);
            this.tabReception.Controls.Add(this.gbOrder);
            this.tabReception.Controls.Add(this.gbBuffer);
            this.tabReception.UseVisualStyleBackColor = true;
            this.tabReception.Text = "1. Recepción y TDA (Fase 2)";
            this.tabReception.Name = "tabReception";
            this.tabReception.TabIndex = 0;
            // 
            // gbCustomer
            // 
            this.gbCustomer.Controls.Add(this.lblCustomerName);
            this.gbCustomer.Controls.Add(this._txtCustomerName);
            this.gbCustomer.Controls.Add(this.lblCustomerPhone);
            this.gbCustomer.Controls.Add(this._txtCustomerPhone);
            this.gbCustomer.Controls.Add(this.lblCustomerAddress);
            this.gbCustomer.Controls.Add(this._txtCustomerAddress);
            this.gbCustomer.Controls.Add(this.lblCustomerZip);
            this.gbCustomer.Controls.Add(this._cmbCustomerZip);
            this.gbCustomer.Controls.Add(this.btnRegisterCustomer);
            this.gbCustomer.Location = new System.Drawing.Point(10, 10);
            this.gbCustomer.Size = new System.Drawing.Size(380, 197);
            this.gbCustomer.TabStop = false;
            this.gbCustomer.Text = "Registrar cliente";
            this.gbCustomer.Name = "gbCustomer";
            this.gbCustomer.TabIndex = 0;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = false;
            this.lblCustomerName.Location = new System.Drawing.Point(15, 31);
            this.lblCustomerName.Size = new System.Drawing.Size(90, 20);
            this.lblCustomerName.Text = "Nombre";
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.TabIndex = 0;
            // 
            // _txtCustomerName
            // 
            this._txtCustomerName.Location = new System.Drawing.Point(100, 28);
            this._txtCustomerName.Size = new System.Drawing.Size(265, 23);
            this._txtCustomerName.Name = "_txtCustomerName";
            this._txtCustomerName.TabIndex = 1;
            // 
            // lblCustomerPhone
            // 
            this.lblCustomerPhone.AutoSize = false;
            this.lblCustomerPhone.Location = new System.Drawing.Point(15, 63);
            this.lblCustomerPhone.Size = new System.Drawing.Size(90, 20);
            this.lblCustomerPhone.Text = "Teléfono";
            this.lblCustomerPhone.Name = "lblCustomerPhone";
            this.lblCustomerPhone.TabIndex = 2;
            // 
            // _txtCustomerPhone
            // 
            this._txtCustomerPhone.Location = new System.Drawing.Point(100, 60);
            this._txtCustomerPhone.Size = new System.Drawing.Size(265, 23);
            this._txtCustomerPhone.Name = "_txtCustomerPhone";
            this._txtCustomerPhone.TabIndex = 3;
            // 
            // lblCustomerAddress
            // 
            this.lblCustomerAddress.AutoSize = false;
            this.lblCustomerAddress.Location = new System.Drawing.Point(15, 95);
            this.lblCustomerAddress.Size = new System.Drawing.Size(90, 20);
            this.lblCustomerAddress.Text = "Dirección";
            this.lblCustomerAddress.Name = "lblCustomerAddress";
            this.lblCustomerAddress.TabIndex = 4;
            // 
            // _txtCustomerAddress
            // 
            this._txtCustomerAddress.Location = new System.Drawing.Point(100, 92);
            this._txtCustomerAddress.Size = new System.Drawing.Size(265, 23);
            this._txtCustomerAddress.Name = "_txtCustomerAddress";
            this._txtCustomerAddress.TabIndex = 5;
            // 
            // lblCustomerZip
            // 
            this.lblCustomerZip.AutoSize = false;
            this.lblCustomerZip.Location = new System.Drawing.Point(15, 127);
            this.lblCustomerZip.Size = new System.Drawing.Size(90, 20);
            this.lblCustomerZip.Text = "Zona (C.P.)";
            this.lblCustomerZip.Name = "lblCustomerZip";
            this.lblCustomerZip.TabIndex = 6;
            // 
            // _cmbCustomerZip
            // 
            this._cmbCustomerZip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCustomerZip.FormattingEnabled = true;
            this._cmbCustomerZip.Location = new System.Drawing.Point(100, 124);
            this._cmbCustomerZip.Size = new System.Drawing.Size(265, 23);
            this._cmbCustomerZip.Name = "_cmbCustomerZip";
            this._cmbCustomerZip.TabIndex = 7;
            // 
            // btnRegisterCustomer
            // 
            this.btnRegisterCustomer.Location = new System.Drawing.Point(100, 157);
            this.btnRegisterCustomer.Size = new System.Drawing.Size(150, 28);
            this.btnRegisterCustomer.Text = "Registrar cliente";
            this.btnRegisterCustomer.UseVisualStyleBackColor = true;
            this.btnRegisterCustomer.Name = "btnRegisterCustomer";
            this.btnRegisterCustomer.TabIndex = 8;
            this.btnRegisterCustomer.Click += new System.EventHandler(this.btnRegisterCustomer_Click);
            // 
            // gbCustomers
            // 
            this.gbCustomers.Controls.Add(this._lvCustomers);
            this.gbCustomers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
            this.gbCustomers.Location = new System.Drawing.Point(10, 217);
            this.gbCustomers.Size = new System.Drawing.Size(380, 458);
            this.gbCustomers.TabStop = false;
            this.gbCustomers.Text = "Clientes (índice hash por id)";
            this.gbCustomers.Name = "gbCustomers";
            this.gbCustomers.TabIndex = 1;
            // 
            // colCustomers1
            // 
            this.colCustomers1.Text = "Id";
            this.colCustomers1.Width = 45;
            this.colCustomers1.Name = "colCustomers1";
            // 
            // colCustomers2
            // 
            this.colCustomers2.Text = "Nombre";
            this.colCustomers2.Width = 85;
            this.colCustomers2.Name = "colCustomers2";
            // 
            // colCustomers3
            // 
            this.colCustomers3.Text = "Teléfono";
            this.colCustomers3.Width = 75;
            this.colCustomers3.Name = "colCustomers3";
            // 
            // colCustomers4
            // 
            this.colCustomers4.Text = "Dirección";
            this.colCustomers4.Width = 90;
            this.colCustomers4.Name = "colCustomers4";
            // 
            // colCustomers5
            // 
            this.colCustomers5.Text = "C.P.";
            this.colCustomers5.Width = 55;
            this.colCustomers5.Name = "colCustomers5";
            // 
            // _lvCustomers
            // 
            this._lvCustomers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colCustomers1, this.colCustomers2, this.colCustomers3, this.colCustomers4, this.colCustomers5 });
            this._lvCustomers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
            this._lvCustomers.FullRowSelect = true;
            this._lvCustomers.GridLines = true;
            this._lvCustomers.HideSelection = false;
            this._lvCustomers.Location = new System.Drawing.Point(10, 22);
            this._lvCustomers.MultiSelect = false;
            this._lvCustomers.Size = new System.Drawing.Size(360, 423);
            this._lvCustomers.View = System.Windows.Forms.View.Details;
            this._lvCustomers.Name = "_lvCustomers";
            this._lvCustomers.TabIndex = 0;
            // 
            // gbOrder
            // 
            this.gbOrder.Controls.Add(this.lblOrderCustomer);
            this.gbOrder.Controls.Add(this._cmbOrderCustomer);
            this.gbOrder.Controls.Add(this.lblWeight);
            this.gbOrder.Controls.Add(this._txtWeight);
            this.gbOrder.Controls.Add(this.lblLength);
            this.gbOrder.Controls.Add(this._txtLength);
            this.gbOrder.Controls.Add(this.lblWidth);
            this.gbOrder.Controls.Add(this._txtWidth);
            this.gbOrder.Controls.Add(this.lblHeight);
            this.gbOrder.Controls.Add(this._txtHeight);
            this.gbOrder.Controls.Add(this.lblZip);
            this.gbOrder.Controls.Add(this._txtZip);
            this.gbOrder.Controls.Add(this.lblService);
            this.gbOrder.Controls.Add(this._cmbService);
            this.gbOrder.Controls.Add(this.btnAddPackage);
            this.gbOrder.Controls.Add(this._lvDraft);
            this.gbOrder.Controls.Add(this.btnRemovePackage);
            this.gbOrder.Controls.Add(this.btnCreateOrder);
            this.gbOrder.Controls.Add(this._chkAutoRelease);
            this.gbOrder.Location = new System.Drawing.Point(400, 10);
            this.gbOrder.Size = new System.Drawing.Size(750, 255);
            this.gbOrder.TabStop = false;
            this.gbOrder.Text = "Nuevo pedido";
            this.gbOrder.Name = "gbOrder";
            this.gbOrder.TabIndex = 2;
            // 
            // lblOrderCustomer
            // 
            this.lblOrderCustomer.AutoSize = false;
            this.lblOrderCustomer.Location = new System.Drawing.Point(15, 31);
            this.lblOrderCustomer.Size = new System.Drawing.Size(90, 20);
            this.lblOrderCustomer.Text = "Cliente";
            this.lblOrderCustomer.Name = "lblOrderCustomer";
            this.lblOrderCustomer.TabIndex = 0;
            // 
            // _cmbOrderCustomer
            // 
            this._cmbOrderCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbOrderCustomer.FormattingEnabled = true;
            this._cmbOrderCustomer.Location = new System.Drawing.Point(100, 28);
            this._cmbOrderCustomer.Size = new System.Drawing.Size(300, 23);
            this._cmbOrderCustomer.Name = "_cmbOrderCustomer";
            this._cmbOrderCustomer.SelectedIndexChanged += new System.EventHandler(this._cmbOrderCustomer_SelectedIndexChanged);
            this._cmbOrderCustomer.TabIndex = 1;
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = false;
            this.lblWeight.Location = new System.Drawing.Point(15, 65);
            this.lblWeight.Size = new System.Drawing.Size(75, 20);
            this.lblWeight.Text = "Peso (kg)";
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.TabIndex = 2;
            // 
            // _txtWeight
            // 
            this._txtWeight.Location = new System.Drawing.Point(95, 62);
            this._txtWeight.Size = new System.Drawing.Size(55, 23);
            this._txtWeight.Text = "5";
            this._txtWeight.Name = "_txtWeight";
            this._txtWeight.TabIndex = 3;
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = false;
            this.lblLength.Location = new System.Drawing.Point(160, 65);
            this.lblLength.Size = new System.Drawing.Size(15, 20);
            this.lblLength.Text = "L";
            this.lblLength.Name = "lblLength";
            this.lblLength.TabIndex = 4;
            // 
            // _txtLength
            // 
            this._txtLength.Location = new System.Drawing.Point(178, 62);
            this._txtLength.Size = new System.Drawing.Size(45, 23);
            this._txtLength.Text = "30";
            this._txtLength.Name = "_txtLength";
            this._txtLength.TabIndex = 5;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = false;
            this.lblWidth.Location = new System.Drawing.Point(232, 65);
            this.lblWidth.Size = new System.Drawing.Size(18, 20);
            this.lblWidth.Text = "An";
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.TabIndex = 6;
            // 
            // _txtWidth
            // 
            this._txtWidth.Location = new System.Drawing.Point(252, 62);
            this._txtWidth.Size = new System.Drawing.Size(45, 23);
            this._txtWidth.Text = "20";
            this._txtWidth.Name = "_txtWidth";
            this._txtWidth.TabIndex = 7;
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = false;
            this.lblHeight.Location = new System.Drawing.Point(306, 65);
            this.lblHeight.Size = new System.Drawing.Size(15, 20);
            this.lblHeight.Text = "Al";
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.TabIndex = 8;
            // 
            // _txtHeight
            // 
            this._txtHeight.Location = new System.Drawing.Point(324, 62);
            this._txtHeight.Size = new System.Drawing.Size(45, 23);
            this._txtHeight.Text = "15";
            this._txtHeight.Name = "_txtHeight";
            this._txtHeight.TabIndex = 9;
            // 
            // lblZip
            // 
            this.lblZip.AutoSize = false;
            this.lblZip.Location = new System.Drawing.Point(380, 65);
            this.lblZip.Size = new System.Drawing.Size(30, 20);
            this.lblZip.Text = "C.P.";
            this.lblZip.Name = "lblZip";
            this.lblZip.TabIndex = 10;
            // 
            // _txtZip
            // 
            this._txtZip.Location = new System.Drawing.Point(410, 62);
            this._txtZip.Size = new System.Drawing.Size(65, 23);
            this._txtZip.Text = "25000";
            this._txtZip.Name = "_txtZip";
            this._txtZip.TabIndex = 11;
            // 
            // lblService
            // 
            this.lblService.AutoSize = false;
            this.lblService.Location = new System.Drawing.Point(487, 65);
            this.lblService.Size = new System.Drawing.Size(52, 20);
            this.lblService.Text = "Servicio";
            this.lblService.Name = "lblService";
            this.lblService.TabIndex = 12;
            // 
            // _cmbService
            // 
            this._cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbService.FormattingEnabled = true;
            this._cmbService.Items.AddRange(new object[] { "Estándar", "Express" });
            this._cmbService.Location = new System.Drawing.Point(540, 62);
            this._cmbService.Size = new System.Drawing.Size(90, 23);
            this._cmbService.SelectedIndex = 0;
            this._cmbService.Name = "_cmbService";
            this._cmbService.TabIndex = 13;
            // 
            // btnAddPackage
            // 
            this.btnAddPackage.Location = new System.Drawing.Point(634, 60);
            this.btnAddPackage.Size = new System.Drawing.Size(106, 28);
            this.btnAddPackage.Text = "Agregar paquete";
            this.btnAddPackage.UseVisualStyleBackColor = true;
            this.btnAddPackage.Name = "btnAddPackage";
            this.btnAddPackage.TabIndex = 14;
            this.btnAddPackage.Click += new System.EventHandler(this.btnAddPackage_Click);
            // 
            // colDraft1
            // 
            this.colDraft1.Text = "Peso (kg)";
            this.colDraft1.Width = 75;
            this.colDraft1.Name = "colDraft1";
            // 
            // colDraft2
            // 
            this.colDraft2.Text = "Largo (cm)";
            this.colDraft2.Width = 75;
            this.colDraft2.Name = "colDraft2";
            // 
            // colDraft3
            // 
            this.colDraft3.Text = "Ancho (cm)";
            this.colDraft3.Width = 75;
            this.colDraft3.Name = "colDraft3";
            // 
            // colDraft4
            // 
            this.colDraft4.Text = "Alto (cm)";
            this.colDraft4.Width = 75;
            this.colDraft4.Name = "colDraft4";
            // 
            // colDraft5
            // 
            this.colDraft5.Text = "C.P.";
            this.colDraft5.Width = 180;
            this.colDraft5.Name = "colDraft5";
            // 
            // colDraft6
            // 
            this.colDraft6.Text = "Servicio";
            this.colDraft6.Width = 90;
            this.colDraft6.Name = "colDraft6";
            // 
            // _lvDraft
            // 
            this._lvDraft.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colDraft1, this.colDraft2, this.colDraft3, this.colDraft4, this.colDraft5, this.colDraft6 });
            this._lvDraft.FullRowSelect = true;
            this._lvDraft.GridLines = true;
            this._lvDraft.HideSelection = false;
            this._lvDraft.Location = new System.Drawing.Point(15, 98);
            this._lvDraft.MultiSelect = false;
            this._lvDraft.Size = new System.Drawing.Size(720, 100);
            this._lvDraft.View = System.Windows.Forms.View.Details;
            this._lvDraft.Name = "_lvDraft";
            this._lvDraft.TabIndex = 15;
            // 
            // btnRemovePackage
            // 
            this.btnRemovePackage.Location = new System.Drawing.Point(15, 210);
            this.btnRemovePackage.Size = new System.Drawing.Size(130, 28);
            this.btnRemovePackage.Text = "Quitar seleccionado";
            this.btnRemovePackage.UseVisualStyleBackColor = true;
            this.btnRemovePackage.Name = "btnRemovePackage";
            this.btnRemovePackage.TabIndex = 16;
            this.btnRemovePackage.Click += new System.EventHandler(this.btnRemovePackage_Click);
            // 
            // btnCreateOrder
            // 
            this.btnCreateOrder.Location = new System.Drawing.Point(155, 210);
            this.btnCreateOrder.Size = new System.Drawing.Size(130, 28);
            this.btnCreateOrder.Text = "Crear pedido";
            this.btnCreateOrder.UseVisualStyleBackColor = true;
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.TabIndex = 17;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
            // 
            // _chkAutoRelease
            // 
            this._chkAutoRelease.Checked = true;
            this._chkAutoRelease.Location = new System.Drawing.Point(305, 214);
            this._chkAutoRelease.Size = new System.Drawing.Size(340, 22);
            this._chkAutoRelease.Text = "Liberar automáticamente a la cola de despacho";
            this._chkAutoRelease.UseVisualStyleBackColor = true;
            this._chkAutoRelease.Name = "_chkAutoRelease";
            this._chkAutoRelease.TabIndex = 18;
            // 
            // gbBuffer
            // 
            this.gbBuffer.Controls.Add(this.lblBufferKind);
            this.gbBuffer.Controls.Add(this._cmbBufferKind);
            this.gbBuffer.Controls.Add(this.lblBufferCapacity);
            this.gbBuffer.Controls.Add(this._txtBufferCapacity);
            this.gbBuffer.Controls.Add(this.btnApplyBuffer);
            this.gbBuffer.Controls.Add(this.btnReleaseAll);
            this.gbBuffer.Controls.Add(this._lblBufferInfo);
            this.gbBuffer.Controls.Add(this._barBuffer);
            this.gbBuffer.Controls.Add(this._lvBuffer);
            this.gbBuffer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.gbBuffer.Location = new System.Drawing.Point(400, 275);
            this.gbBuffer.Size = new System.Drawing.Size(750, 400);
            this.gbBuffer.TabStop = false;
            this.gbBuffer.Text = "Buffer de recepción (arreglo circular)";
            this.gbBuffer.Name = "gbBuffer";
            this.gbBuffer.TabIndex = 3;
            // 
            // lblBufferKind
            // 
            this.lblBufferKind.AutoSize = false;
            this.lblBufferKind.Location = new System.Drawing.Point(15, 31);
            this.lblBufferKind.Size = new System.Drawing.Size(84, 20);
            this.lblBufferKind.Text = "Tipo de buffer";
            this.lblBufferKind.Name = "lblBufferKind";
            this.lblBufferKind.TabIndex = 0;
            // 
            // _cmbBufferKind
            // 
            this._cmbBufferKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbBufferKind.FormattingEnabled = true;
            this._cmbBufferKind.Items.AddRange(new object[] { "Estático", "Dinámico" });
            this._cmbBufferKind.Location = new System.Drawing.Point(100, 28);
            this._cmbBufferKind.Size = new System.Drawing.Size(100, 23);
            this._cmbBufferKind.SelectedIndex = 0;
            this._cmbBufferKind.Name = "_cmbBufferKind";
            this._cmbBufferKind.TabIndex = 1;
            // 
            // lblBufferCapacity
            // 
            this.lblBufferCapacity.AutoSize = false;
            this.lblBufferCapacity.Location = new System.Drawing.Point(210, 31);
            this.lblBufferCapacity.Size = new System.Drawing.Size(60, 20);
            this.lblBufferCapacity.Text = "Capacidad";
            this.lblBufferCapacity.Name = "lblBufferCapacity";
            this.lblBufferCapacity.TabIndex = 2;
            // 
            // _txtBufferCapacity
            // 
            this._txtBufferCapacity.Location = new System.Drawing.Point(272, 28);
            this._txtBufferCapacity.Size = new System.Drawing.Size(60, 23);
            this._txtBufferCapacity.Text = "10";
            this._txtBufferCapacity.Name = "_txtBufferCapacity";
            this._txtBufferCapacity.TabIndex = 3;
            // 
            // btnApplyBuffer
            // 
            this.btnApplyBuffer.Location = new System.Drawing.Point(345, 26);
            this.btnApplyBuffer.Size = new System.Drawing.Size(200, 28);
            this.btnApplyBuffer.Text = "Aplicar (requiere buffer vacío)";
            this.btnApplyBuffer.UseVisualStyleBackColor = true;
            this.btnApplyBuffer.Name = "btnApplyBuffer";
            this.btnApplyBuffer.TabIndex = 4;
            this.btnApplyBuffer.Click += new System.EventHandler(this.btnApplyBuffer_Click);
            // 
            // btnReleaseAll
            // 
            this.btnReleaseAll.Location = new System.Drawing.Point(552, 26);
            this.btnReleaseAll.Size = new System.Drawing.Size(178, 28);
            this.btnReleaseAll.Text = "Liberar todo a la cola";
            this.btnReleaseAll.UseVisualStyleBackColor = true;
            this.btnReleaseAll.Name = "btnReleaseAll";
            this.btnReleaseAll.TabIndex = 5;
            this.btnReleaseAll.Click += new System.EventHandler(this.btnReleaseAll_Click);
            // 
            // _lblBufferInfo
            // 
            this._lblBufferInfo.AutoSize = false;
            this._lblBufferInfo.Location = new System.Drawing.Point(15, 66);
            this._lblBufferInfo.Size = new System.Drawing.Size(715, 20);
            this._lblBufferInfo.Name = "_lblBufferInfo";
            this._lblBufferInfo.TabIndex = 6;
            // 
            // _barBuffer
            // 
            this._barBuffer.Location = new System.Drawing.Point(15, 90);
            this._barBuffer.Size = new System.Drawing.Size(715, 18);
            this._barBuffer.Name = "_barBuffer";
            this._barBuffer.TabIndex = 7;
            // 
            // colBuffer1
            // 
            this.colBuffer1.Text = "Pedido";
            this.colBuffer1.Width = 80;
            this.colBuffer1.Name = "colBuffer1";
            // 
            // colBuffer2
            // 
            this.colBuffer2.Text = "Cliente";
            this.colBuffer2.Width = 150;
            this.colBuffer2.Name = "colBuffer2";
            // 
            // colBuffer3
            // 
            this.colBuffer3.Text = "Servicio";
            this.colBuffer3.Width = 80;
            this.colBuffer3.Name = "colBuffer3";
            // 
            // colBuffer4
            // 
            this.colBuffer4.Text = "Paquetes";
            this.colBuffer4.Width = 70;
            this.colBuffer4.Name = "colBuffer4";
            // 
            // colBuffer5
            // 
            this.colBuffer5.Text = "Peso (kg)";
            this.colBuffer5.Width = 85;
            this.colBuffer5.Name = "colBuffer5";
            // 
            // colBuffer6
            // 
            this.colBuffer6.Text = "Estado";
            this.colBuffer6.Width = 85;
            this.colBuffer6.Name = "colBuffer6";
            // 
            // colBuffer7
            // 
            this.colBuffer7.Text = "Llegada #";
            this.colBuffer7.Width = 70;
            this.colBuffer7.Name = "colBuffer7";
            // 
            // colBuffer8
            // 
            this.colBuffer8.Text = "Destino";
            this.colBuffer8.Width = 95;
            this.colBuffer8.Name = "colBuffer8";
            // 
            // _lvBuffer
            // 
            this._lvBuffer.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colBuffer1, this.colBuffer2, this.colBuffer3, this.colBuffer4, this.colBuffer5, this.colBuffer6, this.colBuffer7, this.colBuffer8 });
            this._lvBuffer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this._lvBuffer.FullRowSelect = true;
            this._lvBuffer.GridLines = true;
            this._lvBuffer.HideSelection = false;
            this._lvBuffer.Location = new System.Drawing.Point(15, 118);
            this._lvBuffer.MultiSelect = false;
            this._lvBuffer.Size = new System.Drawing.Size(715, 270);
            this._lvBuffer.View = System.Windows.Forms.View.Details;
            this._lvBuffer.Name = "_lvBuffer";
            this._lvBuffer.TabIndex = 8;
            // 
            // tabDispatch
            // 
            this.tabDispatch.Controls.Add(this.gbQueue);
            this.tabDispatch.Controls.Add(this.gbFleetLoad);
            this.tabDispatch.Controls.Add(this.gbDispatched);
            this.tabDispatch.Controls.Add(this.gbAudit);
            this.tabDispatch.UseVisualStyleBackColor = true;
            this.tabDispatch.Text = "2. Despacho y auditoría (Fase 3)";
            this.tabDispatch.Name = "tabDispatch";
            this.tabDispatch.TabIndex = 1;
            // 
            // gbQueue
            // 
            this.gbQueue.Controls.Add(this._lvQueue);
            this.gbQueue.Controls.Add(this.btnDispatchNext);
            this.gbQueue.Controls.Add(this.btnCancelSelected);
            this.gbQueue.Controls.Add(this.btnUndoLast);
            this.gbQueue.Controls.Add(this._lblQueueInfo);
            this.gbQueue.Location = new System.Drawing.Point(10, 10);
            this.gbQueue.Size = new System.Drawing.Size(570, 310);
            this.gbQueue.TabStop = false;
            this.gbQueue.Text = "Cola de prioridad (montículo binario): primero Express, luego FIFO";
            this.gbQueue.Name = "gbQueue";
            this.gbQueue.TabIndex = 0;
            // 
            // colQueue1
            // 
            this.colQueue1.Text = "#";
            this.colQueue1.Width = 30;
            this.colQueue1.Name = "colQueue1";
            // 
            // colQueue2
            // 
            this.colQueue2.Text = "Pedido";
            this.colQueue2.Width = 70;
            this.colQueue2.Name = "colQueue2";
            // 
            // colQueue3
            // 
            this.colQueue3.Text = "Cliente";
            this.colQueue3.Width = 100;
            this.colQueue3.Name = "colQueue3";
            // 
            // colQueue4
            // 
            this.colQueue4.Text = "Servicio";
            this.colQueue4.Width = 65;
            this.colQueue4.Name = "colQueue4";
            // 
            // colQueue5
            // 
            this.colQueue5.Text = "Paquetes";
            this.colQueue5.Width = 60;
            this.colQueue5.Name = "colQueue5";
            // 
            // colQueue6
            // 
            this.colQueue6.Text = "Peso (kg)";
            this.colQueue6.Width = 70;
            this.colQueue6.Name = "colQueue6";
            // 
            // colQueue7
            // 
            this.colQueue7.Text = "Llegada #";
            this.colQueue7.Width = 55;
            this.colQueue7.Name = "colQueue7";
            // 
            // colQueue8
            // 
            this.colQueue8.Text = "Destino";
            this.colQueue8.Width = 95;
            this.colQueue8.Name = "colQueue8";
            // 
            // _lvQueue
            // 
            this._lvQueue.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colQueue1, this.colQueue2, this.colQueue3, this.colQueue4, this.colQueue5, this.colQueue6, this.colQueue7, this.colQueue8 });
            this._lvQueue.FullRowSelect = true;
            this._lvQueue.GridLines = true;
            this._lvQueue.HideSelection = false;
            this._lvQueue.Location = new System.Drawing.Point(10, 22);
            this._lvQueue.MultiSelect = false;
            this._lvQueue.Size = new System.Drawing.Size(550, 225);
            this._lvQueue.View = System.Windows.Forms.View.Details;
            this._lvQueue.Name = "_lvQueue";
            this._lvQueue.TabIndex = 0;
            // 
            // btnDispatchNext
            // 
            this.btnDispatchNext.Location = new System.Drawing.Point(10, 256);
            this.btnDispatchNext.Size = new System.Drawing.Size(132, 28);
            this.btnDispatchNext.Text = "Despachar siguiente";
            this.btnDispatchNext.UseVisualStyleBackColor = true;
            this.btnDispatchNext.Name = "btnDispatchNext";
            this.btnDispatchNext.TabIndex = 1;
            this.btnDispatchNext.Click += new System.EventHandler(this.btnDispatchNext_Click);
            // 
            // btnCancelSelected
            // 
            this.btnCancelSelected.Location = new System.Drawing.Point(152, 256);
            this.btnCancelSelected.Size = new System.Drawing.Size(132, 28);
            this.btnCancelSelected.Text = "Cancelar selección";
            this.btnCancelSelected.UseVisualStyleBackColor = true;
            this.btnCancelSelected.Name = "btnCancelSelected";
            this.btnCancelSelected.TabIndex = 2;
            this.btnCancelSelected.Click += new System.EventHandler(this.btnCancelSelected_Click);
            // 
            // btnUndoLast
            // 
            this.btnUndoLast.Location = new System.Drawing.Point(292, 256);
            this.btnUndoLast.Size = new System.Drawing.Size(165, 28);
            this.btnUndoLast.Text = "Deshacer última operación";
            this.btnUndoLast.UseVisualStyleBackColor = true;
            this.btnUndoLast.Name = "btnUndoLast";
            this.btnUndoLast.TabIndex = 3;
            this.btnUndoLast.Click += new System.EventHandler(this.btnUndoLast_Click);
            // 
            // _lblQueueInfo
            // 
            this._lblQueueInfo.AutoSize = false;
            this._lblQueueInfo.Location = new System.Drawing.Point(10, 288);
            this._lblQueueInfo.Size = new System.Drawing.Size(550, 18);
            this._lblQueueInfo.Name = "_lblQueueInfo";
            this._lblQueueInfo.TabIndex = 4;
            // 
            // gbFleetLoad
            // 
            this.gbFleetLoad.Controls.Add(this._lvFleet);
            this.gbFleetLoad.Controls.Add(this.lblFleetNote);
            this.gbFleetLoad.Location = new System.Drawing.Point(590, 10);
            this.gbFleetLoad.Size = new System.Drawing.Size(560, 310);
            this.gbFleetLoad.TabStop = false;
            this.gbFleetLoad.Text = "Flota y carga (asignación por mejor ajuste)";
            this.gbFleetLoad.Name = "gbFleetLoad";
            this.gbFleetLoad.TabIndex = 1;
            // 
            // colFleet1
            // 
            this.colFleet1.Text = "Placa";
            this.colFleet1.Width = 75;
            this.colFleet1.Name = "colFleet1";
            // 
            // colFleet2
            // 
            this.colFleet2.Text = "Descripción";
            this.colFleet2.Width = 110;
            this.colFleet2.Name = "colFleet2";
            // 
            // colFleet3
            // 
            this.colFleet3.Text = "Capacidad (kg)";
            this.colFleet3.Width = 90;
            this.colFleet3.Name = "colFleet3";
            // 
            // colFleet4
            // 
            this.colFleet4.Text = "Carga (kg)";
            this.colFleet4.Width = 75;
            this.colFleet4.Name = "colFleet4";
            // 
            // colFleet5
            // 
            this.colFleet5.Text = "Disponible (kg)";
            this.colFleet5.Width = 95;
            this.colFleet5.Name = "colFleet5";
            // 
            // colFleet6
            // 
            this.colFleet6.Text = "Pedidos";
            this.colFleet6.Width = 55;
            this.colFleet6.Name = "colFleet6";
            // 
            // _lvFleet
            // 
            this._lvFleet.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colFleet1, this.colFleet2, this.colFleet3, this.colFleet4, this.colFleet5, this.colFleet6 });
            this._lvFleet.FullRowSelect = true;
            this._lvFleet.GridLines = true;
            this._lvFleet.HideSelection = false;
            this._lvFleet.Location = new System.Drawing.Point(10, 22);
            this._lvFleet.MultiSelect = false;
            this._lvFleet.Size = new System.Drawing.Size(540, 225);
            this._lvFleet.View = System.Windows.Forms.View.Details;
            this._lvFleet.Name = "_lvFleet";
            this._lvFleet.TabIndex = 0;
            // 
            // lblFleetNote
            // 
            this.lblFleetNote.AutoSize = false;
            this.lblFleetNote.Location = new System.Drawing.Point(10, 256);
            this.lblFleetNote.Size = new System.Drawing.Size(540, 40);
            this.lblFleetNote.Text = "El pedido se asigna al vehículo con menor capacidad restante que aún pueda cargarlo.";
            this.lblFleetNote.Name = "lblFleetNote";
            this.lblFleetNote.TabIndex = 1;
            // 
            // gbDispatched
            // 
            this.gbDispatched.Controls.Add(this._lvDispatched);
            this.gbDispatched.Controls.Add(this.btnMarkDelivered);
            this.gbDispatched.Location = new System.Drawing.Point(10, 330);
            this.gbDispatched.Size = new System.Drawing.Size(570, 345);
            this.gbDispatched.TabStop = false;
            this.gbDispatched.Text = "Pedidos asignados a vehículos";
            this.gbDispatched.Name = "gbDispatched";
            this.gbDispatched.TabIndex = 2;
            // 
            // colDispatched1
            // 
            this.colDispatched1.Text = "Pedido";
            this.colDispatched1.Width = 70;
            this.colDispatched1.Name = "colDispatched1";
            // 
            // colDispatched2
            // 
            this.colDispatched2.Text = "Vehículo";
            this.colDispatched2.Width = 70;
            this.colDispatched2.Name = "colDispatched2";
            // 
            // colDispatched3
            // 
            this.colDispatched3.Text = "Cliente";
            this.colDispatched3.Width = 100;
            this.colDispatched3.Name = "colDispatched3";
            // 
            // colDispatched4
            // 
            this.colDispatched4.Text = "Peso (kg)";
            this.colDispatched4.Width = 65;
            this.colDispatched4.Name = "colDispatched4";
            // 
            // colDispatched5
            // 
            this.colDispatched5.Text = "Servicio";
            this.colDispatched5.Width = 70;
            this.colDispatched5.Name = "colDispatched5";
            // 
            // colDispatched6
            // 
            this.colDispatched6.Text = "Estado";
            this.colDispatched6.Width = 75;
            this.colDispatched6.Name = "colDispatched6";
            // 
            // colDispatched7
            // 
            this.colDispatched7.Text = "Destino";
            this.colDispatched7.Width = 95;
            this.colDispatched7.Name = "colDispatched7";
            // 
            // _lvDispatched
            // 
            this._lvDispatched.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colDispatched1, this.colDispatched2, this.colDispatched3, this.colDispatched4, this.colDispatched5, this.colDispatched6, this.colDispatched7 });
            this._lvDispatched.FullRowSelect = true;
            this._lvDispatched.GridLines = true;
            this._lvDispatched.HideSelection = false;
            this._lvDispatched.Location = new System.Drawing.Point(10, 22);
            this._lvDispatched.MultiSelect = false;
            this._lvDispatched.Size = new System.Drawing.Size(550, 275);
            this._lvDispatched.View = System.Windows.Forms.View.Details;
            this._lvDispatched.Name = "_lvDispatched";
            this._lvDispatched.TabIndex = 0;
            // 
            // btnMarkDelivered
            // 
            this.btnMarkDelivered.Location = new System.Drawing.Point(10, 308);
            this.btnMarkDelivered.Size = new System.Drawing.Size(230, 28);
            this.btnMarkDelivered.Text = "Marcar seleccionado como entregado";
            this.btnMarkDelivered.UseVisualStyleBackColor = true;
            this.btnMarkDelivered.Name = "btnMarkDelivered";
            this.btnMarkDelivered.TabIndex = 1;
            this.btnMarkDelivered.Click += new System.EventHandler(this.btnMarkDelivered_Click);
            // 
            // gbAudit
            // 
            this.gbAudit.Controls.Add(this._lvAudit);
            this.gbAudit.Controls.Add(this._lblAuditInfo);
            this.gbAudit.Location = new System.Drawing.Point(590, 330);
            this.gbAudit.Size = new System.Drawing.Size(560, 345);
            this.gbAudit.TabStop = false;
            this.gbAudit.Text = "Pila de auditoría (más reciente primero, tope de la pila en la primera fila)";
            this.gbAudit.Name = "gbAudit";
            this.gbAudit.TabIndex = 3;
            // 
            // colAudit1
            // 
            this.colAudit1.Text = "#";
            this.colAudit1.Width = 35;
            this.colAudit1.Name = "colAudit1";
            // 
            // colAudit2
            // 
            this.colAudit2.Text = "Hora";
            this.colAudit2.Width = 65;
            this.colAudit2.Name = "colAudit2";
            // 
            // colAudit3
            // 
            this.colAudit3.Text = "Operación";
            this.colAudit3.Width = 110;
            this.colAudit3.Name = "colAudit3";
            // 
            // colAudit4
            // 
            this.colAudit4.Text = "Pedido";
            this.colAudit4.Width = 75;
            this.colAudit4.Name = "colAudit4";
            // 
            // colAudit5
            // 
            this.colAudit5.Text = "Descripción";
            this.colAudit5.Width = 250;
            this.colAudit5.Name = "colAudit5";
            // 
            // _lvAudit
            // 
            this._lvAudit.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colAudit1, this.colAudit2, this.colAudit3, this.colAudit4, this.colAudit5 });
            this._lvAudit.FullRowSelect = true;
            this._lvAudit.GridLines = true;
            this._lvAudit.HideSelection = false;
            this._lvAudit.Location = new System.Drawing.Point(10, 22);
            this._lvAudit.MultiSelect = false;
            this._lvAudit.Size = new System.Drawing.Size(540, 285);
            this._lvAudit.View = System.Windows.Forms.View.Details;
            this._lvAudit.Name = "_lvAudit";
            this._lvAudit.TabIndex = 0;
            // 
            // _lblAuditInfo
            // 
            this._lblAuditInfo.AutoSize = false;
            this._lblAuditInfo.Location = new System.Drawing.Point(10, 316);
            this._lblAuditInfo.Size = new System.Drawing.Size(540, 20);
            this._lblAuditInfo.Name = "_lblAuditInfo";
            this._lblAuditInfo.TabIndex = 1;
            // 
            // tabCatalog
            // 
            this.tabCatalog.Controls.Add(this.gbIndex);
            this.tabCatalog.Controls.Add(this.gbInventory);
            this.tabCatalog.Controls.Add(this.gbBench);
            this.tabCatalog.UseVisualStyleBackColor = true;
            this.tabCatalog.Text = "3. Catálogo y búsqueda (Fase 4)";
            this.tabCatalog.Name = "tabCatalog";
            this.tabCatalog.TabIndex = 2;
            // 
            // gbIndex
            // 
            this.gbIndex.Controls.Add(this.lblIndexKind);
            this.gbIndex.Controls.Add(this._cmbIndexKind);
            this.gbIndex.Controls.Add(this.btnApplyIndex);
            this.gbIndex.Controls.Add(this.lblSearchGuide);
            this.gbIndex.Controls.Add(this._txtSearchGuide);
            this.gbIndex.Controls.Add(this.btnSearch);
            this.gbIndex.Controls.Add(this.btnDelete);
            this.gbIndex.Controls.Add(this.lblLocation);
            this.gbIndex.Controls.Add(this._txtLocation);
            this.gbIndex.Controls.Add(this.btnUpdateLocation);
            this.gbIndex.Controls.Add(this._lblSearchResult);
            this.gbIndex.Controls.Add(this.lblManualHint);
            this.gbIndex.Controls.Add(this.lblManualGuide);
            this.gbIndex.Controls.Add(this._txtManualGuide);
            this.gbIndex.Controls.Add(this.lblManualKg);
            this.gbIndex.Controls.Add(this._txtManualWeight);
            this.gbIndex.Controls.Add(this.lblManualZip);
            this.gbIndex.Controls.Add(this._txtManualZip);
            this.gbIndex.Controls.Add(this._cmbManualService);
            this.gbIndex.Controls.Add(this.btnInsertManual);
            this.gbIndex.Controls.Add(this.lblDemo);
            this.gbIndex.Controls.Add(this._txtDemoCount);
            this.gbIndex.Controls.Add(this.btnGenerateDemo);
            this.gbIndex.Controls.Add(this._lblStructure);
            this.gbIndex.Location = new System.Drawing.Point(10, 10);
            this.gbIndex.Size = new System.Drawing.Size(570, 345);
            this.gbIndex.TabStop = false;
            this.gbIndex.Text = "Índice de paquetes por número de guía";
            this.gbIndex.Name = "gbIndex";
            this.gbIndex.TabIndex = 0;
            // 
            // lblIndexKind
            // 
            this.lblIndexKind.AutoSize = false;
            this.lblIndexKind.Location = new System.Drawing.Point(15, 28);
            this.lblIndexKind.Size = new System.Drawing.Size(90, 20);
            this.lblIndexKind.Text = "Estructura";
            this.lblIndexKind.Name = "lblIndexKind";
            this.lblIndexKind.TabIndex = 0;
            // 
            // _cmbIndexKind
            // 
            this._cmbIndexKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbIndexKind.FormattingEnabled = true;
            this._cmbIndexKind.Items.AddRange(new object[] { "Tabla hash (encadenamiento)", "Árbol binario de búsqueda" });
            this._cmbIndexKind.Location = new System.Drawing.Point(110, 25);
            this._cmbIndexKind.Size = new System.Drawing.Size(200, 23);
            this._cmbIndexKind.SelectedIndex = 0;
            this._cmbIndexKind.Name = "_cmbIndexKind";
            this._cmbIndexKind.TabIndex = 1;
            // 
            // btnApplyIndex
            // 
            this.btnApplyIndex.Location = new System.Drawing.Point(320, 23);
            this.btnApplyIndex.Size = new System.Drawing.Size(80, 28);
            this.btnApplyIndex.Text = "Aplicar";
            this.btnApplyIndex.UseVisualStyleBackColor = true;
            this.btnApplyIndex.Name = "btnApplyIndex";
            this.btnApplyIndex.TabIndex = 2;
            this.btnApplyIndex.Click += new System.EventHandler(this.btnApplyIndex_Click);
            // 
            // lblSearchGuide
            // 
            this.lblSearchGuide.AutoSize = false;
            this.lblSearchGuide.Location = new System.Drawing.Point(15, 63);
            this.lblSearchGuide.Size = new System.Drawing.Size(90, 20);
            this.lblSearchGuide.Text = "Número de guía";
            this.lblSearchGuide.Name = "lblSearchGuide";
            this.lblSearchGuide.TabIndex = 3;
            // 
            // _txtSearchGuide
            // 
            this._txtSearchGuide.Location = new System.Drawing.Point(110, 60);
            this._txtSearchGuide.Size = new System.Drawing.Size(200, 23);
            this._txtSearchGuide.Name = "_txtSearchGuide";
            this._txtSearchGuide.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(320, 58);
            this.btnSearch.Size = new System.Drawing.Size(75, 28);
            this.btnSearch.Text = "Buscar";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(400, 58);
            this.btnDelete.Size = new System.Drawing.Size(75, 28);
            this.btnDelete.Text = "Eliminar";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = false;
            this.lblLocation.Location = new System.Drawing.Point(15, 98);
            this.lblLocation.Size = new System.Drawing.Size(90, 20);
            this.lblLocation.Text = "Ubicación";
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.TabIndex = 7;
            // 
            // _txtLocation
            // 
            this._txtLocation.Location = new System.Drawing.Point(110, 95);
            this._txtLocation.Size = new System.Drawing.Size(200, 23);
            this._txtLocation.Name = "_txtLocation";
            this._txtLocation.TabIndex = 8;
            // 
            // btnUpdateLocation
            // 
            this.btnUpdateLocation.Location = new System.Drawing.Point(320, 93);
            this.btnUpdateLocation.Size = new System.Drawing.Size(140, 28);
            this.btnUpdateLocation.Text = "Actualizar ubicación";
            this.btnUpdateLocation.UseVisualStyleBackColor = true;
            this.btnUpdateLocation.Name = "btnUpdateLocation";
            this.btnUpdateLocation.TabIndex = 9;
            this.btnUpdateLocation.Click += new System.EventHandler(this.btnUpdateLocation_Click);
            // 
            // _lblSearchResult
            // 
            this._lblSearchResult.AutoSize = false;
            this._lblSearchResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblSearchResult.Location = new System.Drawing.Point(15, 130);
            this._lblSearchResult.Size = new System.Drawing.Size(540, 70);
            this._lblSearchResult.Text = "Busca un número de guía para ver el paquete y el número de comparaciones.";
            this._lblSearchResult.Name = "_lblSearchResult";
            this._lblSearchResult.TabIndex = 10;
            // 
            // lblManualHint
            // 
            this.lblManualHint.AutoSize = false;
            this.lblManualHint.Location = new System.Drawing.Point(15, 211);
            this.lblManualHint.Size = new System.Drawing.Size(540, 20);
            this.lblManualHint.Text = "Insertar un paquete manualmente (10 x 10 x 10 cm). Deja la guía vacía para generar una.";
            this.lblManualHint.Name = "lblManualHint";
            this.lblManualHint.TabIndex = 11;
            // 
            // lblManualGuide
            // 
            this.lblManualGuide.AutoSize = false;
            this.lblManualGuide.Location = new System.Drawing.Point(15, 238);
            this.lblManualGuide.Size = new System.Drawing.Size(40, 20);
            this.lblManualGuide.Text = "Guía";
            this.lblManualGuide.Name = "lblManualGuide";
            this.lblManualGuide.TabIndex = 12;
            // 
            // _txtManualGuide
            // 
            this._txtManualGuide.Location = new System.Drawing.Point(58, 235);
            this._txtManualGuide.Size = new System.Drawing.Size(110, 23);
            this._txtManualGuide.Name = "_txtManualGuide";
            this._txtManualGuide.TabIndex = 13;
            // 
            // lblManualKg
            // 
            this.lblManualKg.AutoSize = false;
            this.lblManualKg.Location = new System.Drawing.Point(178, 238);
            this.lblManualKg.Size = new System.Drawing.Size(22, 20);
            this.lblManualKg.Text = "kg";
            this.lblManualKg.Name = "lblManualKg";
            this.lblManualKg.TabIndex = 14;
            // 
            // _txtManualWeight
            // 
            this._txtManualWeight.Location = new System.Drawing.Point(202, 235);
            this._txtManualWeight.Size = new System.Drawing.Size(45, 23);
            this._txtManualWeight.Text = "2";
            this._txtManualWeight.Name = "_txtManualWeight";
            this._txtManualWeight.TabIndex = 15;
            // 
            // lblManualZip
            // 
            this.lblManualZip.AutoSize = false;
            this.lblManualZip.Location = new System.Drawing.Point(257, 238);
            this.lblManualZip.Size = new System.Drawing.Size(30, 20);
            this.lblManualZip.Text = "C.P.";
            this.lblManualZip.Name = "lblManualZip";
            this.lblManualZip.TabIndex = 16;
            // 
            // _txtManualZip
            // 
            this._txtManualZip.Location = new System.Drawing.Point(288, 235);
            this._txtManualZip.Size = new System.Drawing.Size(60, 23);
            this._txtManualZip.Text = "25000";
            this._txtManualZip.Name = "_txtManualZip";
            this._txtManualZip.TabIndex = 17;
            // 
            // _cmbManualService
            // 
            this._cmbManualService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbManualService.FormattingEnabled = true;
            this._cmbManualService.Items.AddRange(new object[] { "Estándar", "Express" });
            this._cmbManualService.Location = new System.Drawing.Point(358, 235);
            this._cmbManualService.Size = new System.Drawing.Size(90, 23);
            this._cmbManualService.SelectedIndex = 0;
            this._cmbManualService.Name = "_cmbManualService";
            this._cmbManualService.TabIndex = 18;
            // 
            // btnInsertManual
            // 
            this.btnInsertManual.Location = new System.Drawing.Point(458, 233);
            this.btnInsertManual.Size = new System.Drawing.Size(90, 28);
            this.btnInsertManual.Text = "Insertar";
            this.btnInsertManual.UseVisualStyleBackColor = true;
            this.btnInsertManual.Name = "btnInsertManual";
            this.btnInsertManual.TabIndex = 19;
            this.btnInsertManual.Click += new System.EventHandler(this.btnInsertManual_Click);
            // 
            // lblDemo
            // 
            this.lblDemo.AutoSize = false;
            this.lblDemo.Location = new System.Drawing.Point(15, 275);
            this.lblDemo.Size = new System.Drawing.Size(140, 20);
            this.lblDemo.Text = "Generar paquetes demo";
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.TabIndex = 20;
            // 
            // _txtDemoCount
            // 
            this._txtDemoCount.Location = new System.Drawing.Point(160, 272);
            this._txtDemoCount.Size = new System.Drawing.Size(70, 23);
            this._txtDemoCount.Text = "1000";
            this._txtDemoCount.Name = "_txtDemoCount";
            this._txtDemoCount.TabIndex = 21;
            // 
            // btnGenerateDemo
            // 
            this.btnGenerateDemo.Location = new System.Drawing.Point(240, 270);
            this.btnGenerateDemo.Size = new System.Drawing.Size(90, 28);
            this.btnGenerateDemo.Text = "Generar";
            this.btnGenerateDemo.UseVisualStyleBackColor = true;
            this.btnGenerateDemo.Name = "btnGenerateDemo";
            this.btnGenerateDemo.TabIndex = 22;
            this.btnGenerateDemo.Click += new System.EventHandler(this.btnGenerateDemo_Click);
            // 
            // _lblStructure
            // 
            this._lblStructure.AutoSize = false;
            this._lblStructure.Location = new System.Drawing.Point(15, 308);
            this._lblStructure.Size = new System.Drawing.Size(540, 32);
            this._lblStructure.Name = "_lblStructure";
            this._lblStructure.TabIndex = 23;
            // 
            // gbInventory
            // 
            this.gbInventory.Controls.Add(this._lvInventory);
            this.gbInventory.Controls.Add(this._lblInventory);
            this.gbInventory.Controls.Add(this.btnRefreshCatalog);
            this.gbInventory.Location = new System.Drawing.Point(590, 10);
            this.gbInventory.Size = new System.Drawing.Size(560, 345);
            this.gbInventory.TabStop = false;
            this.gbInventory.Text = "Inventario del almacén (paquetes indexados)";
            this.gbInventory.Name = "gbInventory";
            this.gbInventory.TabIndex = 1;
            // 
            // colInventory1
            // 
            this.colInventory1.Text = "Guía";
            this.colInventory1.Width = 105;
            this.colInventory1.Name = "colInventory1";
            // 
            // colInventory2
            // 
            this.colInventory2.Text = "Peso";
            this.colInventory2.Width = 55;
            this.colInventory2.Name = "colInventory2";
            // 
            // colInventory3
            // 
            this.colInventory3.Text = "C.P. (zona)";
            this.colInventory3.Width = 150;
            this.colInventory3.Name = "colInventory3";
            // 
            // colInventory4
            // 
            this.colInventory4.Text = "Servicio";
            this.colInventory4.Width = 65;
            this.colInventory4.Name = "colInventory4";
            // 
            // colInventory5
            // 
            this.colInventory5.Text = "Estado";
            this.colInventory5.Width = 80;
            this.colInventory5.Name = "colInventory5";
            // 
            // colInventory6
            // 
            this.colInventory6.Text = "Pedido";
            this.colInventory6.Width = 75;
            this.colInventory6.Name = "colInventory6";
            // 
            // colInventory7
            // 
            this.colInventory7.Text = "Ubicación";
            this.colInventory7.Width = 90;
            this.colInventory7.Name = "colInventory7";
            // 
            // _lvInventory
            // 
            this._lvInventory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colInventory1, this.colInventory2, this.colInventory3, this.colInventory4, this.colInventory5, this.colInventory6, this.colInventory7 });
            this._lvInventory.FullRowSelect = true;
            this._lvInventory.GridLines = true;
            this._lvInventory.HideSelection = false;
            this._lvInventory.Location = new System.Drawing.Point(10, 22);
            this._lvInventory.MultiSelect = false;
            this._lvInventory.Size = new System.Drawing.Size(540, 285);
            this._lvInventory.View = System.Windows.Forms.View.Details;
            this._lvInventory.Name = "_lvInventory";
            this._lvInventory.TabIndex = 0;
            // 
            // _lblInventory
            // 
            this._lblInventory.AutoSize = false;
            this._lblInventory.Location = new System.Drawing.Point(10, 315);
            this._lblInventory.Size = new System.Drawing.Size(430, 20);
            this._lblInventory.Name = "_lblInventory";
            this._lblInventory.TabIndex = 1;
            // 
            // btnRefreshCatalog
            // 
            this.btnRefreshCatalog.Location = new System.Drawing.Point(450, 310);
            this.btnRefreshCatalog.Size = new System.Drawing.Size(90, 28);
            this.btnRefreshCatalog.Text = "Actualizar";
            this.btnRefreshCatalog.UseVisualStyleBackColor = true;
            this.btnRefreshCatalog.Name = "btnRefreshCatalog";
            this.btnRefreshCatalog.TabIndex = 2;
            this.btnRefreshCatalog.Click += new System.EventHandler(this.btnRefreshCatalog_Click);
            // 
            // gbBench
            // 
            this.gbBench.Controls.Add(this.lblSearches);
            this.gbBench.Controls.Add(this._txtSearches);
            this.gbBench.Controls.Add(this._btnBenchmark);
            this.gbBench.Controls.Add(this._lblBenchmark);
            this.gbBench.Controls.Add(this._lvBenchmark);
            this.gbBench.Controls.Add(this._chart);
            this.gbBench.Location = new System.Drawing.Point(10, 365);
            this.gbBench.Size = new System.Drawing.Size(1140, 310);
            this.gbBench.TabStop = false;
            this.gbBench.Text = "Prueba de rendimiento de búsqueda: secuencial vs ABB vs tabla hash";
            this.gbBench.Name = "gbBench";
            this.gbBench.TabIndex = 2;
            // 
            // lblSearches
            // 
            this.lblSearches.AutoSize = false;
            this.lblSearches.Location = new System.Drawing.Point(15, 28);
            this.lblSearches.Size = new System.Drawing.Size(115, 20);
            this.lblSearches.Text = "Búsquedas por tamaño";
            this.lblSearches.Name = "lblSearches";
            this.lblSearches.TabIndex = 0;
            // 
            // _txtSearches
            // 
            this._txtSearches.Location = new System.Drawing.Point(130, 25);
            this._txtSearches.Size = new System.Drawing.Size(70, 23);
            this._txtSearches.Text = "2000";
            this._txtSearches.Name = "_txtSearches";
            this._txtSearches.TabIndex = 1;
            // 
            // _btnBenchmark
            // 
            this._btnBenchmark.Location = new System.Drawing.Point(215, 23);
            this._btnBenchmark.Size = new System.Drawing.Size(290, 28);
            this._btnBenchmark.Text = "Ejecutar prueba (10,000 / 50,000 / 100,000)";
            this._btnBenchmark.UseVisualStyleBackColor = true;
            this._btnBenchmark.Name = "_btnBenchmark";
            this._btnBenchmark.TabIndex = 2;
            this._btnBenchmark.Click += new System.EventHandler(this._btnBenchmark_Click);
            // 
            // _lblBenchmark
            // 
            this._lblBenchmark.AutoSize = false;
            this._lblBenchmark.Location = new System.Drawing.Point(515, 28);
            this._lblBenchmark.Size = new System.Drawing.Size(600, 20);
            this._lblBenchmark.Name = "_lblBenchmark";
            this._lblBenchmark.TabIndex = 3;
            // 
            // colBenchmark1
            // 
            this.colBenchmark1.Text = "n";
            this.colBenchmark1.Width = 65;
            this.colBenchmark1.Name = "colBenchmark1";
            // 
            // colBenchmark2
            // 
            this.colBenchmark2.Text = "Sec (µs)";
            this.colBenchmark2.Width = 70;
            this.colBenchmark2.Name = "colBenchmark2";
            // 
            // colBenchmark3
            // 
            this.colBenchmark3.Text = "ABB (µs)";
            this.colBenchmark3.Width = 65;
            this.colBenchmark3.Name = "colBenchmark3";
            // 
            // colBenchmark4
            // 
            this.colBenchmark4.Text = "Hash (µs)";
            this.colBenchmark4.Width = 70;
            this.colBenchmark4.Name = "colBenchmark4";
            // 
            // colBenchmark5
            // 
            this.colBenchmark5.Text = "Sec comp";
            this.colBenchmark5.Width = 70;
            this.colBenchmark5.Name = "colBenchmark5";
            // 
            // colBenchmark6
            // 
            this.colBenchmark6.Text = "ABB comp";
            this.colBenchmark6.Width = 65;
            this.colBenchmark6.Name = "colBenchmark6";
            // 
            // colBenchmark7
            // 
            this.colBenchmark7.Text = "Hash comp";
            this.colBenchmark7.Width = 70;
            this.colBenchmark7.Name = "colBenchmark7";
            // 
            // colBenchmark8
            // 
            this.colBenchmark8.Text = "Ins ABB (ms)";
            this.colBenchmark8.Width = 80;
            this.colBenchmark8.Name = "colBenchmark8";
            // 
            // colBenchmark9
            // 
            this.colBenchmark9.Text = "Ins Hash (ms)";
            this.colBenchmark9.Width = 85;
            this.colBenchmark9.Name = "colBenchmark9";
            // 
            // colBenchmark10
            // 
            this.colBenchmark10.Text = "Alt ABB";
            this.colBenchmark10.Width = 55;
            this.colBenchmark10.Name = "colBenchmark10";
            // 
            // colBenchmark11
            // 
            this.colBenchmark11.Text = "Carga";
            this.colBenchmark11.Width = 50;
            this.colBenchmark11.Name = "colBenchmark11";
            // 
            // _lvBenchmark
            // 
            this._lvBenchmark.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colBenchmark1, this.colBenchmark2, this.colBenchmark3, this.colBenchmark4, this.colBenchmark5, this.colBenchmark6, this.colBenchmark7, this.colBenchmark8, this.colBenchmark9, this.colBenchmark10, this.colBenchmark11 });
            this._lvBenchmark.FullRowSelect = true;
            this._lvBenchmark.GridLines = true;
            this._lvBenchmark.HideSelection = false;
            this._lvBenchmark.Location = new System.Drawing.Point(15, 62);
            this._lvBenchmark.MultiSelect = false;
            this._lvBenchmark.Size = new System.Drawing.Size(700, 235);
            this._lvBenchmark.View = System.Windows.Forms.View.Details;
            this._lvBenchmark.Name = "_lvBenchmark";
            this._lvBenchmark.TabIndex = 4;
            // 
            // _chart
            // 
            this._chart.Location = new System.Drawing.Point(725, 62);
            this._chart.Size = new System.Drawing.Size(400, 235);
            this._chart.Name = "_chart";
            this._chart.TabIndex = 5;
            // 
            // tabNetwork
            // 
            this.tabNetwork.Controls.Add(this.gbNode);
            this.tabNetwork.Controls.Add(this.gbRoad);
            this.tabNetwork.Controls.Add(this.gbNodes);
            this.tabNetwork.Controls.Add(this.gbFleetEditor);
            this.tabNetwork.UseVisualStyleBackColor = true;
            this.tabNetwork.Text = "4. Red y flota (Fase 2)";
            this.tabNetwork.Name = "tabNetwork";
            this.tabNetwork.TabIndex = 3;
            // 
            // gbNode
            // 
            this.gbNode.Controls.Add(this.lblNodeName);
            this.gbNode.Controls.Add(this._txtNodeName);
            this.gbNode.Controls.Add(this.lblNodeType);
            this.gbNode.Controls.Add(this._cmbNodeType);
            this.gbNode.Controls.Add(this.lblNodeZip);
            this.gbNode.Controls.Add(this._txtNodeZip);
            this.gbNode.Controls.Add(this.btnAddNode);
            this.gbNode.Location = new System.Drawing.Point(10, 10);
            this.gbNode.Size = new System.Drawing.Size(380, 125);
            this.gbNode.TabStop = false;
            this.gbNode.Text = "Agregar nodo";
            this.gbNode.Name = "gbNode";
            this.gbNode.TabIndex = 0;
            // 
            // lblNodeName
            // 
            this.lblNodeName.AutoSize = false;
            this.lblNodeName.Location = new System.Drawing.Point(15, 31);
            this.lblNodeName.Size = new System.Drawing.Size(60, 20);
            this.lblNodeName.Text = "Nombre";
            this.lblNodeName.Name = "lblNodeName";
            this.lblNodeName.TabIndex = 0;
            // 
            // _txtNodeName
            // 
            this._txtNodeName.Location = new System.Drawing.Point(80, 28);
            this._txtNodeName.Size = new System.Drawing.Size(280, 23);
            this._txtNodeName.Name = "_txtNodeName";
            this._txtNodeName.TabIndex = 1;
            // 
            // lblNodeType
            // 
            this.lblNodeType.AutoSize = false;
            this.lblNodeType.Location = new System.Drawing.Point(15, 63);
            this.lblNodeType.Size = new System.Drawing.Size(60, 20);
            this.lblNodeType.Text = "Tipo";
            this.lblNodeType.Name = "lblNodeType";
            this.lblNodeType.TabIndex = 2;
            // 
            // _cmbNodeType
            // 
            this._cmbNodeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbNodeType.FormattingEnabled = true;
            this._cmbNodeType.Items.AddRange(new object[] { "Almacén central", "Centro de acopio", "Domicilio de entrega" });
            this._cmbNodeType.Location = new System.Drawing.Point(80, 60);
            this._cmbNodeType.Size = new System.Drawing.Size(200, 23);
            this._cmbNodeType.SelectedIndex = 0;
            this._cmbNodeType.Name = "_cmbNodeType";
            this._cmbNodeType.TabIndex = 3;
            // 
            // lblNodeZip
            // 
            this.lblNodeZip.AutoSize = false;
            this.lblNodeZip.Location = new System.Drawing.Point(290, 63);
            this.lblNodeZip.Size = new System.Drawing.Size(30, 20);
            this.lblNodeZip.Text = "C.P.";
            this.lblNodeZip.Name = "lblNodeZip";
            this.lblNodeZip.TabIndex = 5;
            // 
            // _txtNodeZip
            // 
            this._txtNodeZip.Location = new System.Drawing.Point(322, 60);
            this._txtNodeZip.MaxLength = 5;
            this._txtNodeZip.Size = new System.Drawing.Size(48, 23);
            this._txtNodeZip.Name = "_txtNodeZip";
            this._txtNodeZip.TabIndex = 6;
            // 
            // btnAddNode
            // 
            this.btnAddNode.Location = new System.Drawing.Point(80, 90);
            this.btnAddNode.Size = new System.Drawing.Size(110, 28);
            this.btnAddNode.Text = "Agregar nodo";
            this.btnAddNode.UseVisualStyleBackColor = true;
            this.btnAddNode.Name = "btnAddNode";
            this.btnAddNode.TabIndex = 4;
            this.btnAddNode.Click += new System.EventHandler(this.btnAddNode_Click);
            // 
            // gbRoad
            // 
            this.gbRoad.Controls.Add(this.lblRoadFrom);
            this.gbRoad.Controls.Add(this._cmbRoadFrom);
            this.gbRoad.Controls.Add(this.lblRoadTo);
            this.gbRoad.Controls.Add(this._cmbRoadTo);
            this.gbRoad.Controls.Add(this.lblRoadKm);
            this.gbRoad.Controls.Add(this._txtRoadKm);
            this.gbRoad.Controls.Add(this._chkBidirectional);
            this.gbRoad.Controls.Add(this.btnAddRoad);
            this.gbRoad.Location = new System.Drawing.Point(400, 10);
            this.gbRoad.Size = new System.Drawing.Size(750, 125);
            this.gbRoad.TabStop = false;
            this.gbRoad.Text = "Agregar camino (arista ponderada)";
            this.gbRoad.Name = "gbRoad";
            this.gbRoad.TabIndex = 1;
            // 
            // lblRoadFrom
            // 
            this.lblRoadFrom.AutoSize = false;
            this.lblRoadFrom.Location = new System.Drawing.Point(15, 31);
            this.lblRoadFrom.Size = new System.Drawing.Size(40, 20);
            this.lblRoadFrom.Text = "Desde";
            this.lblRoadFrom.Name = "lblRoadFrom";
            this.lblRoadFrom.TabIndex = 0;
            // 
            // _cmbRoadFrom
            // 
            this._cmbRoadFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRoadFrom.FormattingEnabled = true;
            this._cmbRoadFrom.Location = new System.Drawing.Point(60, 28);
            this._cmbRoadFrom.Size = new System.Drawing.Size(300, 23);
            this._cmbRoadFrom.Name = "_cmbRoadFrom";
            this._cmbRoadFrom.TabIndex = 1;
            // 
            // lblRoadTo
            // 
            this.lblRoadTo.AutoSize = false;
            this.lblRoadTo.Location = new System.Drawing.Point(376, 31);
            this.lblRoadTo.Size = new System.Drawing.Size(34, 20);
            this.lblRoadTo.Text = "Hasta";
            this.lblRoadTo.Name = "lblRoadTo";
            this.lblRoadTo.TabIndex = 2;
            // 
            // _cmbRoadTo
            // 
            this._cmbRoadTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRoadTo.FormattingEnabled = true;
            this._cmbRoadTo.Location = new System.Drawing.Point(410, 28);
            this._cmbRoadTo.Size = new System.Drawing.Size(300, 23);
            this._cmbRoadTo.Name = "_cmbRoadTo";
            this._cmbRoadTo.TabIndex = 3;
            // 
            // lblRoadKm
            // 
            this.lblRoadKm.AutoSize = false;
            this.lblRoadKm.Location = new System.Drawing.Point(15, 65);
            this.lblRoadKm.Size = new System.Drawing.Size(90, 20);
            this.lblRoadKm.Text = "Distancia (km)";
            this.lblRoadKm.Name = "lblRoadKm";
            this.lblRoadKm.TabIndex = 4;
            // 
            // _txtRoadKm
            // 
            this._txtRoadKm.Location = new System.Drawing.Point(110, 62);
            this._txtRoadKm.Size = new System.Drawing.Size(70, 23);
            this._txtRoadKm.Text = "10";
            this._txtRoadKm.Name = "_txtRoadKm";
            this._txtRoadKm.TabIndex = 5;
            // 
            // _chkBidirectional
            // 
            this._chkBidirectional.Checked = true;
            this._chkBidirectional.Location = new System.Drawing.Point(200, 64);
            this._chkBidirectional.Size = new System.Drawing.Size(180, 22);
            this._chkBidirectional.Text = "Camino de doble sentido";
            this._chkBidirectional.UseVisualStyleBackColor = true;
            this._chkBidirectional.Name = "_chkBidirectional";
            this._chkBidirectional.TabIndex = 6;
            // 
            // btnAddRoad
            // 
            this.btnAddRoad.Location = new System.Drawing.Point(60, 90);
            this.btnAddRoad.Size = new System.Drawing.Size(110, 28);
            this.btnAddRoad.Text = "Agregar camino";
            this.btnAddRoad.UseVisualStyleBackColor = true;
            this.btnAddRoad.Name = "btnAddRoad";
            this.btnAddRoad.TabIndex = 7;
            this.btnAddRoad.Click += new System.EventHandler(this.btnAddRoad_Click);
            // 
            // gbNodes
            // 
            this.gbNodes.Controls.Add(this._lvNodes);
            this.gbNodes.Controls.Add(this._lblNetworkInfo);
            this.gbNodes.Location = new System.Drawing.Point(10, 145);
            this.gbNodes.Size = new System.Drawing.Size(1140, 270);
            this.gbNodes.TabStop = false;
            this.gbNodes.Text = "Red de distribución (listas de adyacencia)";
            this.gbNodes.Name = "gbNodes";
            this.gbNodes.TabIndex = 2;
            // 
            // colNodes1
            // 
            this.colNodes1.Text = "Código";
            this.colNodes1.Width = 60;
            this.colNodes1.Name = "colNodes1";
            // 
            // colNodes2
            // 
            this.colNodes2.Text = "Nombre";
            this.colNodes2.Width = 230;
            this.colNodes2.Name = "colNodes2";
            // 
            // colNodes3
            // 
            this.colNodes3.Text = "Tipo";
            this.colNodes3.Width = 130;
            this.colNodes3.Name = "colNodes3";
            // 
            // colNodes4
            // 
            this.colNodes4.Text = "Caminos";
            this.colNodes4.Width = 60;
            this.colNodes4.Name = "colNodes4";
            // 
            // colNodes5
            // 
            this.colNodes5.Text = "Caminos de salida (lista enlazada)";
            this.colNodes5.Width = 560;
            this.colNodes5.Name = "colNodes5";
            // 
            // colNodes6
            // 
            this.colNodes6.Text = "C.P.";
            this.colNodes6.Width = 60;
            this.colNodes6.Name = "colNodes6";
            // 
            // _lvNodes
            // 
            this._lvNodes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colNodes1, this.colNodes2, this.colNodes3, this.colNodes6, this.colNodes4, this.colNodes5 });
            this._lvNodes.FullRowSelect = true;
            this._lvNodes.GridLines = true;
            this._lvNodes.HideSelection = false;
            this._lvNodes.Location = new System.Drawing.Point(10, 22);
            this._lvNodes.MultiSelect = false;
            this._lvNodes.Size = new System.Drawing.Size(1120, 215);
            this._lvNodes.View = System.Windows.Forms.View.Details;
            this._lvNodes.Name = "_lvNodes";
            this._lvNodes.TabIndex = 0;
            // 
            // _lblNetworkInfo
            // 
            this._lblNetworkInfo.AutoSize = false;
            this._lblNetworkInfo.Location = new System.Drawing.Point(10, 243);
            this._lblNetworkInfo.Size = new System.Drawing.Size(1120, 20);
            this._lblNetworkInfo.Name = "_lblNetworkInfo";
            this._lblNetworkInfo.TabIndex = 1;
            // 
            // gbFleetEditor
            // 
            this.gbFleetEditor.Controls.Add(this.lblPlate);
            this.gbFleetEditor.Controls.Add(this._txtPlate);
            this.gbFleetEditor.Controls.Add(this.lblVehicleDescription);
            this.gbFleetEditor.Controls.Add(this._txtVehicleDescription);
            this.gbFleetEditor.Controls.Add(this.lblVehicleCapacity);
            this.gbFleetEditor.Controls.Add(this._txtVehicleCapacity);
            this.gbFleetEditor.Controls.Add(this.btnAddVehicle);
            this.gbFleetEditor.Controls.Add(this._lvFleetEditor);
            this.gbFleetEditor.Location = new System.Drawing.Point(10, 425);
            this.gbFleetEditor.Size = new System.Drawing.Size(1140, 250);
            this.gbFleetEditor.TabStop = false;
            this.gbFleetEditor.Text = "Flota (lista enlazada de vehículos)";
            this.gbFleetEditor.Name = "gbFleetEditor";
            this.gbFleetEditor.TabIndex = 3;
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = false;
            this.lblPlate.Location = new System.Drawing.Point(15, 31);
            this.lblPlate.Size = new System.Drawing.Size(45, 20);
            this.lblPlate.Text = "Placa";
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.TabIndex = 0;
            // 
            // _txtPlate
            // 
            this._txtPlate.Location = new System.Drawing.Point(65, 28);
            this._txtPlate.Size = new System.Drawing.Size(90, 23);
            this._txtPlate.Name = "_txtPlate";
            this._txtPlate.TabIndex = 1;
            // 
            // lblVehicleDescription
            // 
            this.lblVehicleDescription.AutoSize = false;
            this.lblVehicleDescription.Location = new System.Drawing.Point(170, 31);
            this.lblVehicleDescription.Size = new System.Drawing.Size(80, 20);
            this.lblVehicleDescription.Text = "Descripción";
            this.lblVehicleDescription.Name = "lblVehicleDescription";
            this.lblVehicleDescription.TabIndex = 2;
            // 
            // _txtVehicleDescription
            // 
            this._txtVehicleDescription.Location = new System.Drawing.Point(255, 28);
            this._txtVehicleDescription.Size = new System.Drawing.Size(200, 23);
            this._txtVehicleDescription.Name = "_txtVehicleDescription";
            this._txtVehicleDescription.TabIndex = 3;
            // 
            // lblVehicleCapacity
            // 
            this.lblVehicleCapacity.AutoSize = false;
            this.lblVehicleCapacity.Location = new System.Drawing.Point(470, 31);
            this.lblVehicleCapacity.Size = new System.Drawing.Size(90, 20);
            this.lblVehicleCapacity.Text = "Capacidad (kg)";
            this.lblVehicleCapacity.Name = "lblVehicleCapacity";
            this.lblVehicleCapacity.TabIndex = 4;
            // 
            // _txtVehicleCapacity
            // 
            this._txtVehicleCapacity.Location = new System.Drawing.Point(565, 28);
            this._txtVehicleCapacity.Size = new System.Drawing.Size(80, 23);
            this._txtVehicleCapacity.Text = "500";
            this._txtVehicleCapacity.Name = "_txtVehicleCapacity";
            this._txtVehicleCapacity.TabIndex = 5;
            // 
            // btnAddVehicle
            // 
            this.btnAddVehicle.Location = new System.Drawing.Point(660, 26);
            this.btnAddVehicle.Size = new System.Drawing.Size(110, 28);
            this.btnAddVehicle.Text = "Agregar vehículo";
            this.btnAddVehicle.UseVisualStyleBackColor = true;
            this.btnAddVehicle.Name = "btnAddVehicle";
            this.btnAddVehicle.TabIndex = 6;
            this.btnAddVehicle.Click += new System.EventHandler(this.btnAddVehicle_Click);
            // 
            // colFleetEditor1
            // 
            this.colFleetEditor1.Text = "Placa";
            this.colFleetEditor1.Width = 100;
            this.colFleetEditor1.Name = "colFleetEditor1";
            // 
            // colFleetEditor2
            // 
            this.colFleetEditor2.Text = "Descripción";
            this.colFleetEditor2.Width = 300;
            this.colFleetEditor2.Name = "colFleetEditor2";
            // 
            // colFleetEditor3
            // 
            this.colFleetEditor3.Text = "Capacidad (kg)";
            this.colFleetEditor3.Width = 120;
            this.colFleetEditor3.Name = "colFleetEditor3";
            // 
            // colFleetEditor4
            // 
            this.colFleetEditor4.Text = "Carga (kg)";
            this.colFleetEditor4.Width = 100;
            this.colFleetEditor4.Name = "colFleetEditor4";
            // 
            // colFleetEditor5
            // 
            this.colFleetEditor5.Text = "Pedidos";
            this.colFleetEditor5.Width = 80;
            this.colFleetEditor5.Name = "colFleetEditor5";
            // 
            // _lvFleetEditor
            // 
            this._lvFleetEditor.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colFleetEditor1, this.colFleetEditor2, this.colFleetEditor3, this.colFleetEditor4, this.colFleetEditor5 });
            this._lvFleetEditor.FullRowSelect = true;
            this._lvFleetEditor.GridLines = true;
            this._lvFleetEditor.HideSelection = false;
            this._lvFleetEditor.Location = new System.Drawing.Point(15, 65);
            this._lvFleetEditor.MultiSelect = false;
            this._lvFleetEditor.Size = new System.Drawing.Size(1110, 170);
            this._lvFleetEditor.View = System.Windows.Forms.View.Details;
            this._lvFleetEditor.Name = "_lvFleetEditor";
            this._lvFleetEditor.TabIndex = 7;
            // 
            // tabRoutes
            // 
            this.tabRoutes.Controls.Add(this.gbRoute);
            this.tabRoutes.Controls.Add(this.gbMap);
            this.tabRoutes.Controls.Add(this.gbSheet);
            this.tabRoutes.Controls.Add(this.gbTrace);
            this.tabRoutes.Controls.Add(this.gbDistances);
            this.tabRoutes.UseVisualStyleBackColor = true;
            this.tabRoutes.Text = "5. Rutas (Fase 5)";
            this.tabRoutes.Name = "tabRoutes";
            this.tabRoutes.TabIndex = 4;
            // 
            // gbRoute
            // 
            this.gbRoute.Controls.Add(this.lblRouteFrom);
            this.gbRoute.Controls.Add(this._cmbRouteFrom);
            this.gbRoute.Controls.Add(this.lblRouteTo);
            this.gbRoute.Controls.Add(this._cmbRouteTo);
            this.gbRoute.Controls.Add(this.lblRouteVehicle);
            this.gbRoute.Controls.Add(this._cmbRouteVehicle);
            this.gbRoute.Controls.Add(this.btnCalculateRoute);
            this.gbRoute.Controls.Add(this.btnDeliveryRoute);
            this.gbRoute.Controls.Add(this.btnSaveRouteSheet);
            this.gbRoute.Controls.Add(this._lblRouteSummary);
            this.gbRoute.Location = new System.Drawing.Point(10, 10);
            this.gbRoute.Size = new System.Drawing.Size(1150, 88);
            this.gbRoute.TabStop = false;
            this.gbRoute.Text = "Rutas (Dijkstra): punto a punto, o reparto completo de un vehículo con pedidos a bordo";
            this.gbRoute.Name = "gbRoute";
            this.gbRoute.TabIndex = 0;
            // 
            // lblRouteFrom
            // 
            this.lblRouteFrom.AutoSize = false;
            this.lblRouteFrom.Location = new System.Drawing.Point(15, 31);
            this.lblRouteFrom.Size = new System.Drawing.Size(45, 20);
            this.lblRouteFrom.Text = "Origen";
            this.lblRouteFrom.Name = "lblRouteFrom";
            this.lblRouteFrom.TabIndex = 0;
            // 
            // _cmbRouteFrom
            // 
            this._cmbRouteFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRouteFrom.FormattingEnabled = true;
            this._cmbRouteFrom.Location = new System.Drawing.Point(65, 28);
            this._cmbRouteFrom.Size = new System.Drawing.Size(185, 23);
            this._cmbRouteFrom.Name = "_cmbRouteFrom";
            this._cmbRouteFrom.TabIndex = 1;
            // 
            // lblRouteTo
            // 
            this.lblRouteTo.AutoSize = false;
            this.lblRouteTo.Location = new System.Drawing.Point(260, 31);
            this.lblRouteTo.Size = new System.Drawing.Size(50, 20);
            this.lblRouteTo.Text = "Destino";
            this.lblRouteTo.Name = "lblRouteTo";
            this.lblRouteTo.TabIndex = 2;
            // 
            // _cmbRouteTo
            // 
            this._cmbRouteTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRouteTo.FormattingEnabled = true;
            this._cmbRouteTo.Location = new System.Drawing.Point(313, 28);
            this._cmbRouteTo.Size = new System.Drawing.Size(185, 23);
            this._cmbRouteTo.Name = "_cmbRouteTo";
            this._cmbRouteTo.TabIndex = 3;
            // 
            // lblRouteVehicle
            // 
            this.lblRouteVehicle.AutoSize = false;
            this.lblRouteVehicle.Location = new System.Drawing.Point(508, 31);
            this.lblRouteVehicle.Size = new System.Drawing.Size(55, 20);
            this.lblRouteVehicle.Text = "Vehículo";
            this.lblRouteVehicle.Name = "lblRouteVehicle";
            this.lblRouteVehicle.TabIndex = 4;
            // 
            // _cmbRouteVehicle
            // 
            this._cmbRouteVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbRouteVehicle.FormattingEnabled = true;
            this._cmbRouteVehicle.Location = new System.Drawing.Point(568, 28);
            this._cmbRouteVehicle.Size = new System.Drawing.Size(140, 23);
            this._cmbRouteVehicle.Name = "_cmbRouteVehicle";
            this._cmbRouteVehicle.TabIndex = 5;
            // 
            // btnCalculateRoute
            // 
            this.btnCalculateRoute.Location = new System.Drawing.Point(718, 26);
            this.btnCalculateRoute.Size = new System.Drawing.Size(135, 28);
            this.btnCalculateRoute.Text = "Ruta punto a punto";
            this.btnCalculateRoute.UseVisualStyleBackColor = true;
            this.btnCalculateRoute.Name = "btnCalculateRoute";
            this.btnCalculateRoute.TabIndex = 6;
            this.btnCalculateRoute.Click += new System.EventHandler(this.btnCalculateRoute_Click);
            // 
            // btnDeliveryRoute
            // 
            this.btnDeliveryRoute.Location = new System.Drawing.Point(861, 26);
            this.btnDeliveryRoute.Size = new System.Drawing.Size(165, 28);
            this.btnDeliveryRoute.Text = "Ruta de reparto del vehículo";
            this.btnDeliveryRoute.UseVisualStyleBackColor = true;
            this.btnDeliveryRoute.Name = "btnDeliveryRoute";
            this.btnDeliveryRoute.TabIndex = 9;
            this.btnDeliveryRoute.Click += new System.EventHandler(this.btnDeliveryRoute_Click);
            // 
            // btnSaveRouteSheet
            // 
            this.btnSaveRouteSheet.Location = new System.Drawing.Point(1034, 26);
            this.btnSaveRouteSheet.Size = new System.Drawing.Size(106, 28);
            this.btnSaveRouteSheet.Text = "Guardar hoja";
            this.btnSaveRouteSheet.UseVisualStyleBackColor = true;
            this.btnSaveRouteSheet.Name = "btnSaveRouteSheet";
            this.btnSaveRouteSheet.TabIndex = 7;
            this.btnSaveRouteSheet.Click += new System.EventHandler(this.btnSaveRouteSheet_Click);
            // 
            // _lblRouteSummary
            // 
            this._lblRouteSummary.AutoSize = false;
            this._lblRouteSummary.Location = new System.Drawing.Point(15, 62);
            this._lblRouteSummary.Size = new System.Drawing.Size(1120, 20);
            this._lblRouteSummary.Text = "Elige origen y destino (ruta punto a punto) o un vehículo con pedidos a bordo (ruta de reparto).";
            this._lblRouteSummary.Name = "_lblRouteSummary";
            this._lblRouteSummary.TabIndex = 8;
            // 
            // gbMap
            // 
            this.gbMap.Controls.Add(this._map);
            this.gbMap.Location = new System.Drawing.Point(10, 104);
            this.gbMap.Size = new System.Drawing.Size(610, 282);
            this.gbMap.TabStop = false;
            this.gbMap.Text = "Demostración gráfica (la ruta óptima en rojo)";
            this.gbMap.Name = "gbMap";
            this.gbMap.TabIndex = 1;
            // 
            // _map
            // 
            this._map.Location = new System.Drawing.Point(10, 22);
            this._map.Size = new System.Drawing.Size(590, 250);
            this._map.Name = "_map";
            this._map.TabIndex = 0;
            // 
            // gbSheet
            // 
            this.gbSheet.Controls.Add(this._txtRouteSheet);
            this.gbSheet.Location = new System.Drawing.Point(630, 104);
            this.gbSheet.Size = new System.Drawing.Size(530, 282);
            this.gbSheet.TabStop = false;
            this.gbSheet.Text = "Hoja de ruta del transportista (recorrido recursivo del camino mínimo)";
            this.gbSheet.Name = "gbSheet";
            this.gbSheet.TabIndex = 2;
            // 
            // _txtRouteSheet
            // 
            this._txtRouteSheet.BackColor = System.Drawing.Color.White;
            this._txtRouteSheet.Font = new System.Drawing.Font("Consolas", 9F);
            this._txtRouteSheet.Location = new System.Drawing.Point(10, 22);
            this._txtRouteSheet.Multiline = true;
            this._txtRouteSheet.ReadOnly = true;
            this._txtRouteSheet.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this._txtRouteSheet.Size = new System.Drawing.Size(510, 250);
            this._txtRouteSheet.WordWrap = false;
            this._txtRouteSheet.Name = "_txtRouteSheet";
            this._txtRouteSheet.TabIndex = 0;
            // 
            // gbTrace
            // 
            this.gbTrace.Controls.Add(this._lvTrace);
            this.gbTrace.Location = new System.Drawing.Point(10, 392);
            this.gbTrace.Size = new System.Drawing.Size(760, 252);
            this.gbTrace.TabStop = false;
            this.gbTrace.Text = "Traza de ejecución de Dijkstra (filas rosadas: nodos de la ruta)";
            this.gbTrace.Name = "gbTrace";
            this.gbTrace.TabIndex = 3;
            // 
            // colTrace1
            // 
            this.colTrace1.Text = "Paso";
            this.colTrace1.Width = 45;
            this.colTrace1.Name = "colTrace1";
            // 
            // colTrace2
            // 
            this.colTrace2.Text = "Nodo extraído";
            this.colTrace2.Width = 165;
            this.colTrace2.Name = "colTrace2";
            // 
            // colTrace3
            // 
            this.colTrace3.Text = "Dist. final";
            this.colTrace3.Width = 70;
            this.colTrace3.Name = "colTrace3";
            // 
            // colTrace4
            // 
            this.colTrace4.Text = "Aristas relajadas (antes -> nuevo)";
            this.colTrace4.Width = 300;
            this.colTrace4.Name = "colTrace4";
            // 
            // colTrace5
            // 
            this.colTrace5.Text = "Cola de prioridad (nodo y km)";
            this.colTrace5.Width = 160;
            this.colTrace5.Name = "colTrace5";
            // 
            // _lvTrace
            // 
            this._lvTrace.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colTrace1, this.colTrace2, this.colTrace3, this.colTrace4, this.colTrace5 });
            this._lvTrace.FullRowSelect = true;
            this._lvTrace.GridLines = true;
            this._lvTrace.HideSelection = false;
            this._lvTrace.Location = new System.Drawing.Point(10, 22);
            this._lvTrace.MultiSelect = false;
            this._lvTrace.Size = new System.Drawing.Size(740, 220);
            this._lvTrace.View = System.Windows.Forms.View.Details;
            this._lvTrace.Name = "_lvTrace";
            this._lvTrace.TabIndex = 0;
            // 
            // gbDistances
            // 
            this.gbDistances.Controls.Add(this._lvDistances);
            this.gbDistances.Location = new System.Drawing.Point(780, 392);
            this.gbDistances.Size = new System.Drawing.Size(380, 252);
            this.gbDistances.TabStop = false;
            this.gbDistances.Text = "Distancias mínimas desde el origen";
            this.gbDistances.Name = "gbDistances";
            this.gbDistances.TabIndex = 4;
            // 
            // colDist1
            // 
            this.colDist1.Text = "Nodo";
            this.colDist1.Width = 165;
            this.colDist1.Name = "colDist1";
            // 
            // colDist2
            // 
            this.colDist2.Text = "Distancia (km)";
            this.colDist2.Width = 90;
            this.colDist2.Name = "colDist2";
            // 
            // colDist3
            // 
            this.colDist3.Text = "Previo";
            this.colDist3.Width = 50;
            this.colDist3.Name = "colDist3";
            // 
            // colDist4
            // 
            this.colDist4.Text = "En ruta";
            this.colDist4.Width = 55;
            this.colDist4.Name = "colDist4";
            // 
            // _lvDistances
            // 
            this._lvDistances.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colDist1, this.colDist2, this.colDist3, this.colDist4 });
            this._lvDistances.FullRowSelect = true;
            this._lvDistances.GridLines = true;
            this._lvDistances.HideSelection = false;
            this._lvDistances.Location = new System.Drawing.Point(10, 22);
            this._lvDistances.MultiSelect = false;
            this._lvDistances.Size = new System.Drawing.Size(360, 220);
            this._lvDistances.View = System.Windows.Forms.View.Details;
            this._lvDistances.Name = "_lvDistances";
            this._lvDistances.TabIndex = 0;
            // 
            // tabSorting
            // 
            this.tabSorting.Controls.Add(this.gbSortBatch);
            this.tabSorting.Controls.Add(this.gbSortBench);
            this.tabSorting.UseVisualStyleBackColor = true;
            this.tabSorting.Text = "6. Ordenamiento (Fase 6)";
            this.tabSorting.Name = "tabSorting";
            this.tabSorting.TabIndex = 5;
            // 
            // gbSortBatch
            // 
            this.gbSortBatch.Controls.Add(this.lblSortCriterion);
            this.gbSortBatch.Controls.Add(this._cmbSortCriterion);
            this.gbSortBatch.Controls.Add(this.lblSortAlgorithm);
            this.gbSortBatch.Controls.Add(this._cmbSortAlgorithm);
            this.gbSortBatch.Controls.Add(this.btnSortCatalog);
            this.gbSortBatch.Controls.Add(this._lblSortResult);
            this.gbSortBatch.Controls.Add(this._lvSortedCatalog);
            this.gbSortBatch.Location = new System.Drawing.Point(10, 10);
            this.gbSortBatch.Size = new System.Drawing.Size(1140, 300);
            this.gbSortBatch.TabStop = false;
            this.gbSortBatch.Text = "Clasificación del catálogo por peso, código postal o urgencia";
            this.gbSortBatch.Name = "gbSortBatch";
            this.gbSortBatch.TabIndex = 0;
            // 
            // lblSortCriterion
            // 
            this.lblSortCriterion.AutoSize = false;
            this.lblSortCriterion.Location = new System.Drawing.Point(15, 28);
            this.lblSortCriterion.Size = new System.Drawing.Size(55, 20);
            this.lblSortCriterion.Text = "Criterio";
            this.lblSortCriterion.Name = "lblSortCriterion";
            this.lblSortCriterion.TabIndex = 0;
            // 
            // _cmbSortCriterion
            // 
            this._cmbSortCriterion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbSortCriterion.FormattingEnabled = true;
            this._cmbSortCriterion.Items.AddRange(new object[] { "Peso (ascendente)", "Código postal (ascendente)", "Urgencia (Express primero)" });
            this._cmbSortCriterion.Location = new System.Drawing.Point(75, 25);
            this._cmbSortCriterion.Size = new System.Drawing.Size(200, 23);
            this._cmbSortCriterion.SelectedIndex = 0;
            this._cmbSortCriterion.Name = "_cmbSortCriterion";
            this._cmbSortCriterion.TabIndex = 1;
            // 
            // lblSortAlgorithm
            // 
            this.lblSortAlgorithm.AutoSize = false;
            this.lblSortAlgorithm.Location = new System.Drawing.Point(295, 28);
            this.lblSortAlgorithm.Size = new System.Drawing.Size(65, 20);
            this.lblSortAlgorithm.Text = "Algoritmo";
            this.lblSortAlgorithm.Name = "lblSortAlgorithm";
            this.lblSortAlgorithm.TabIndex = 2;
            // 
            // _cmbSortAlgorithm
            // 
            this._cmbSortAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbSortAlgorithm.FormattingEnabled = true;
            this._cmbSortAlgorithm.Items.AddRange(new object[] { "QuickSort", "MergeSort", "InsertionSort" });
            this._cmbSortAlgorithm.Location = new System.Drawing.Point(360, 25);
            this._cmbSortAlgorithm.Size = new System.Drawing.Size(130, 23);
            this._cmbSortAlgorithm.SelectedIndex = 0;
            this._cmbSortAlgorithm.Name = "_cmbSortAlgorithm";
            this._cmbSortAlgorithm.TabIndex = 3;
            // 
            // btnSortCatalog
            // 
            this.btnSortCatalog.Location = new System.Drawing.Point(505, 23);
            this.btnSortCatalog.Size = new System.Drawing.Size(150, 28);
            this.btnSortCatalog.Text = "Ordenar catálogo";
            this.btnSortCatalog.UseVisualStyleBackColor = true;
            this.btnSortCatalog.Name = "btnSortCatalog";
            this.btnSortCatalog.TabIndex = 4;
            this.btnSortCatalog.Click += new System.EventHandler(this.btnSortCatalog_Click);
            // 
            // _lblSortResult
            // 
            this._lblSortResult.AutoSize = false;
            this._lblSortResult.Location = new System.Drawing.Point(665, 28);
            this._lblSortResult.Size = new System.Drawing.Size(460, 20);
            this._lblSortResult.Name = "_lblSortResult";
            this._lblSortResult.TabIndex = 5;
            // 
            // 
            // colSorted1
            // 
            this.colSorted1.Text = "#";
            this.colSorted1.Width = 45;
            this.colSorted1.Name = "colSorted1";
            // 
            // colSorted2
            // 
            this.colSorted2.Text = "Guía";
            this.colSorted2.Width = 120;
            this.colSorted2.Name = "colSorted2";
            // 
            // colSorted3
            // 
            this.colSorted3.Text = "Peso (kg)";
            this.colSorted3.Width = 80;
            this.colSorted3.Name = "colSorted3";
            // 
            // colSorted4
            // 
            this.colSorted4.Text = "C.P. (zona)";
            this.colSorted4.Width = 160;
            this.colSorted4.Name = "colSorted4";
            // 
            // colSorted5
            // 
            this.colSorted5.Text = "Servicio";
            this.colSorted5.Width = 80;
            this.colSorted5.Name = "colSorted5";
            // 
            // colSorted6
            // 
            this.colSorted6.Text = "Estado";
            this.colSorted6.Width = 90;
            this.colSorted6.Name = "colSorted6";
            // 
            // colSorted7
            // 
            this.colSorted7.Text = "Pedido";
            this.colSorted7.Width = 90;
            this.colSorted7.Name = "colSorted7";
            // 
            // colSorted8
            // 
            this.colSorted8.Text = "Ubicación";
            this.colSorted8.Width = 130;
            this.colSorted8.Name = "colSorted8";
            // 
            // _lvSortedCatalog
            // 
            this._lvSortedCatalog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colSorted1, this.colSorted2, this.colSorted3, this.colSorted4, this.colSorted5, this.colSorted6, this.colSorted7, this.colSorted8 });
            this._lvSortedCatalog.FullRowSelect = true;
            this._lvSortedCatalog.GridLines = true;
            this._lvSortedCatalog.HideSelection = false;
            this._lvSortedCatalog.Location = new System.Drawing.Point(15, 62);
            this._lvSortedCatalog.MultiSelect = false;
            this._lvSortedCatalog.Size = new System.Drawing.Size(1110, 225);
            this._lvSortedCatalog.View = System.Windows.Forms.View.Details;
            this._lvSortedCatalog.Name = "_lvSortedCatalog";
            this._lvSortedCatalog.TabIndex = 6;
            // 
            // gbSortBench
            // 
            this.gbSortBench.Controls.Add(this.lblSortReps);
            this.gbSortBench.Controls.Add(this._txtSortReps);
            this.gbSortBench.Controls.Add(this._chkSortQuadratic);
            this.gbSortBench.Controls.Add(this.btnSortBenchmark);
            this.gbSortBench.Controls.Add(this.btnSortExport);
            this.gbSortBench.Controls.Add(this._lblSortBenchmark);
            this.gbSortBench.Controls.Add(this._lvSortBench);
            this.gbSortBench.Controls.Add(this._sortChart);
            this.gbSortBench.Location = new System.Drawing.Point(10, 320);
            this.gbSortBench.Size = new System.Drawing.Size(1140, 355);
            this.gbSortBench.TabStop = false;
            this.gbSortBench.Text = "Prueba de rendimiento de ordenamiento: QuickSort vs MergeSort vs InsertionSort (criterio elegido arriba)";
            this.gbSortBench.Name = "gbSortBench";
            this.gbSortBench.TabIndex = 1;
            // 
            // lblSortReps
            // 
            this.lblSortReps.AutoSize = false;
            this.lblSortReps.Location = new System.Drawing.Point(15, 28);
            this.lblSortReps.Size = new System.Drawing.Size(80, 20);
            this.lblSortReps.Text = "Repeticiones";
            this.lblSortReps.Name = "lblSortReps";
            this.lblSortReps.TabIndex = 0;
            // 
            // _txtSortReps
            // 
            this._txtSortReps.Location = new System.Drawing.Point(100, 25);
            this._txtSortReps.Size = new System.Drawing.Size(45, 23);
            this._txtSortReps.Text = "5";
            this._txtSortReps.Name = "_txtSortReps";
            this._txtSortReps.TabIndex = 1;
            // 
            // _chkSortQuadratic
            // 
            this._chkSortQuadratic.Checked = true;
            this._chkSortQuadratic.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkSortQuadratic.Location = new System.Drawing.Point(160, 25);
            this._chkSortQuadratic.Size = new System.Drawing.Size(240, 24);
            this._chkSortQuadratic.Text = "Incluir InsertionSort O(n²) (lento)";
            this._chkSortQuadratic.UseVisualStyleBackColor = true;
            this._chkSortQuadratic.Name = "_chkSortQuadratic";
            this._chkSortQuadratic.TabIndex = 2;
            // 
            // btnSortBenchmark
            // 
            this.btnSortBenchmark.Location = new System.Drawing.Point(410, 23);
            this.btnSortBenchmark.Size = new System.Drawing.Size(290, 28);
            this.btnSortBenchmark.Text = "Ejecutar prueba (10,000 / 50,000 / 100,000)";
            this.btnSortBenchmark.UseVisualStyleBackColor = true;
            this.btnSortBenchmark.Name = "btnSortBenchmark";
            this.btnSortBenchmark.TabIndex = 3;
            this.btnSortBenchmark.Click += new System.EventHandler(this.btnSortBenchmark_Click);
            // 
            // btnSortExport
            // 
            this.btnSortExport.Location = new System.Drawing.Point(710, 23);
            this.btnSortExport.Size = new System.Drawing.Size(110, 28);
            this.btnSortExport.Text = "Exportar CSV";
            this.btnSortExport.UseVisualStyleBackColor = true;
            this.btnSortExport.Name = "btnSortExport";
            this.btnSortExport.TabIndex = 4;
            this.btnSortExport.Click += new System.EventHandler(this.btnSortExport_Click);
            // 
            // _lblSortBenchmark
            // 
            this._lblSortBenchmark.AutoSize = false;
            this._lblSortBenchmark.Location = new System.Drawing.Point(830, 28);
            this._lblSortBenchmark.Size = new System.Drawing.Size(295, 20);
            this._lblSortBenchmark.Name = "_lblSortBenchmark";
            this._lblSortBenchmark.TabIndex = 5;
            // 
            // 
            // colSortBench1
            // 
            this.colSortBench1.Text = "n";
            this.colSortBench1.Width = 65;
            this.colSortBench1.Name = "colSortBench1";
            // 
            // colSortBench2
            // 
            this.colSortBench2.Text = "Quick (ms)";
            this.colSortBench2.Width = 75;
            this.colSortBench2.Name = "colSortBench2";
            // 
            // colSortBench3
            // 
            this.colSortBench3.Text = "Merge (ms)";
            this.colSortBench3.Width = 75;
            this.colSortBench3.Name = "colSortBench3";
            // 
            // colSortBench4
            // 
            this.colSortBench4.Text = "Insert. (ms)";
            this.colSortBench4.Width = 85;
            this.colSortBench4.Name = "colSortBench4";
            // 
            // colSortBench5
            // 
            this.colSortBench5.Text = "Quick comp";
            this.colSortBench5.Width = 95;
            this.colSortBench5.Name = "colSortBench5";
            // 
            // colSortBench6
            // 
            this.colSortBench6.Text = "Merge comp";
            this.colSortBench6.Width = 95;
            this.colSortBench6.Name = "colSortBench6";
            // 
            // colSortBench7
            // 
            this.colSortBench7.Text = "Insert. comp";
            this.colSortBench7.Width = 105;
            this.colSortBench7.Name = "colSortBench7";
            // 
            // colSortBench8
            // 
            this.colSortBench8.Text = "Prof. pila";
            this.colSortBench8.Width = 70;
            this.colSortBench8.Name = "colSortBench8";
            // 
            // _lvSortBench
            // 
            this._lvSortBench.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colSortBench1, this.colSortBench2, this.colSortBench3, this.colSortBench4, this.colSortBench5, this.colSortBench6, this.colSortBench7, this.colSortBench8 });
            this._lvSortBench.FullRowSelect = true;
            this._lvSortBench.GridLines = true;
            this._lvSortBench.HideSelection = false;
            this._lvSortBench.Location = new System.Drawing.Point(15, 62);
            this._lvSortBench.MultiSelect = false;
            this._lvSortBench.Size = new System.Drawing.Size(700, 280);
            this._lvSortBench.View = System.Windows.Forms.View.Details;
            this._lvSortBench.Name = "_lvSortBench";
            this._lvSortBench.TabIndex = 6;
            // 
            // _sortChart
            // 
            this._sortChart.Location = new System.Drawing.Point(725, 62);
            this._sortChart.Size = new System.Drawing.Size(400, 280);
            this._sortChart.Name = "_sortChart";
            this._sortChart.TabIndex = 7;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this._statusLabel });
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 1;
            // 
            // _statusLabel
            // 
            this._statusLabel.Text = "Listo.";
            this._statusLabel.Name = "_statusLabel";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(1190, 760);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión Logística y Enrutamiento Dinámico";
            this.statusStrip.ResumeLayout(false);
            this.gbSortBench.ResumeLayout(false);
            this.gbSortBatch.ResumeLayout(false);
            this.tabSorting.ResumeLayout(false);
            this.gbDistances.ResumeLayout(false);
            this.gbTrace.ResumeLayout(false);
            this.gbSheet.ResumeLayout(false);
            this.gbMap.ResumeLayout(false);
            this.gbRoute.ResumeLayout(false);
            this.tabRoutes.ResumeLayout(false);
            this.gbFleetEditor.ResumeLayout(false);
            this.gbNodes.ResumeLayout(false);
            this.gbRoad.ResumeLayout(false);
            this.gbNode.ResumeLayout(false);
            this.tabNetwork.ResumeLayout(false);
            this.gbBench.ResumeLayout(false);
            this.gbInventory.ResumeLayout(false);
            this.gbIndex.ResumeLayout(false);
            this.tabCatalog.ResumeLayout(false);
            this.gbAudit.ResumeLayout(false);
            this.gbDispatched.ResumeLayout(false);
            this.gbFleetLoad.ResumeLayout(false);
            this.gbQueue.ResumeLayout(false);
            this.tabDispatch.ResumeLayout(false);
            this.gbBuffer.ResumeLayout(false);
            this.gbOrder.ResumeLayout(false);
            this.gbCustomers.ResumeLayout(false);
            this.gbCustomer.ResumeLayout(false);
            this.tabReception.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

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
        private System.Windows.Forms.Button btnMarkDelivered;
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
        private System.Windows.Forms.Label lblManualHint;
        private System.Windows.Forms.Label lblManualGuide;
        private System.Windows.Forms.TextBox _txtManualGuide;
        private System.Windows.Forms.Label lblManualKg;
        private System.Windows.Forms.TextBox _txtManualWeight;
        private System.Windows.Forms.Label lblManualZip;
        private System.Windows.Forms.TextBox _txtManualZip;
        private System.Windows.Forms.ComboBox _cmbManualService;
        private System.Windows.Forms.Button btnInsertManual;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.TextBox _txtDemoCount;
        private System.Windows.Forms.Button btnGenerateDemo;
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
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox _txtPlate;
        private System.Windows.Forms.Label lblVehicleDescription;
        private System.Windows.Forms.TextBox _txtVehicleDescription;
        private System.Windows.Forms.Label lblVehicleCapacity;
        private System.Windows.Forms.TextBox _txtVehicleCapacity;
        private System.Windows.Forms.Button btnAddVehicle;
        private System.Windows.Forms.ColumnHeader colFleetEditor1;
        private System.Windows.Forms.ColumnHeader colFleetEditor2;
        private System.Windows.Forms.ColumnHeader colFleetEditor3;
        private System.Windows.Forms.ColumnHeader colFleetEditor4;
        private System.Windows.Forms.ColumnHeader colFleetEditor5;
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
        private System.Windows.Forms.Button btnSaveRouteSheet;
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
        private System.Windows.Forms.CheckBox _chkSortQuadratic;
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
