namespace LogisticsSystem.Forms;

public partial class MainForm
{
    // Manejadores de eventos conectados desde MainForm.Designer.cs. Cada uno llama al mismo método
    // que antes se invocaba desde la lambda del botón (la lógica no cambia).
    private void btnLoadJson_Click(object? sender, EventArgs e) => Guard(LoadDataFromJson);

    private void btnRegisterCustomer_Click(object? sender, EventArgs e) => Guard(RegisterCustomer);

    private void btnAddPackage_Click(object? sender, EventArgs e) => Guard(AddDraftPackage);

    private void btnRemovePackage_Click(object? sender, EventArgs e) => Guard(RemoveDraftPackage);

    private void btnCreateOrder_Click(object? sender, EventArgs e) => Guard(CreateOrder);

    private void btnApplyBuffer_Click(object? sender, EventArgs e) => Guard(ApplyBuffer);

    private void btnReleaseAll_Click(object? sender, EventArgs e) => Guard(ReleaseAll);

    private void btnDispatchNext_Click(object? sender, EventArgs e) => Guard(DispatchNext);

    private void btnCancelSelected_Click(object? sender, EventArgs e) => Guard(CancelSelected);

    private void btnUndoLast_Click(object? sender, EventArgs e) => Guard(UndoLast);

    private void btnApplyIndex_Click(object? sender, EventArgs e) => Guard(SwitchIndex);

    private void btnSearch_Click(object? sender, EventArgs e) => Guard(SearchGuide);

    private void btnDelete_Click(object? sender, EventArgs e) => Guard(DeleteGuide);

    private void btnUpdateLocation_Click(object? sender, EventArgs e) => Guard(UpdateLocation);

    private void btnGenerateDemo_Click(object? sender, EventArgs e) => Guard(GenerateDemoPackages);

    private void btnRefreshCatalog_Click(object? sender, EventArgs e) => RefreshCatalog();

    private void _cmbInventoryFilter_SelectedIndexChanged(object? sender, EventArgs e) => OnInventoryFilterChanged();

    private void _chkShowDelivered_CheckedChanged(object? sender, EventArgs e) => OnShowDeliveredChanged();

    private void btnClearInventoryFilters_Click(object? sender, EventArgs e) => ClearInventoryFilters();

    private void _lvInventory_SelectedIndexChanged(object? sender, EventArgs e) => SelectPackageFromList(_lvInventory);

    private void _lvSortedCatalog_SelectedIndexChanged(object? sender, EventArgs e) => SelectPackageFromList(_lvSortedCatalog);

    private async void _btnBenchmark_Click(object? sender, EventArgs e) => await RunBenchmarkAsync();

    private void btnAddNode_Click(object? sender, EventArgs e) => Guard(AddNode);

    private void btnAddRoad_Click(object? sender, EventArgs e) => Guard(AddRoad);

    private void btnAddVehicle_Click(object? sender, EventArgs e) => Guard(AddVehicle);

    private void btnCalculateRoute_Click(object? sender, EventArgs e) => Guard(CalculateRoute);

    private void btnDeliveryRoute_Click(object? sender, EventArgs e) => Guard(CalculateDeliveryRoute);

    private void btnCompleteDelivery_Click(object? sender, EventArgs e) => Guard(CompleteVehicleDelivery);

    private void _cmbRouteVehicle_SelectedIndexChanged(object? sender, EventArgs e) => UpdateCompleteDeliveryButton();

    private void _cmbOrderCustomer_SelectedIndexChanged(object? sender, EventArgs e) => FillZipFromCustomer();

    private void btnSaveRouteSheet_Click(object? sender, EventArgs e) => Guard(SaveRouteSheet);

    private void btnToggleRoadBlock_Click(object? sender, EventArgs e) => Guard(ToggleSelectedRoadBlock);

    private void btnUnblockAllRoads_Click(object? sender, EventArgs e) => Guard(UnblockAllRoads);

    private void _cmbRoadBlock_SelectedIndexChanged(object? sender, EventArgs e) => UpdateRoadBlockControls();

    private void btnSortCatalog_Click(object? sender, EventArgs e) => Guard(SortCatalog);

    private async void btnSortBenchmark_Click(object? sender, EventArgs e) => await RunSortBenchmarkAsync();

    private void btnSortExport_Click(object? sender, EventArgs e) => Guard(SaveSortBenchmark);

    private void _cmbDispatchPolicy_SelectedIndexChanged(object? sender, EventArgs e) => SwitchDispatchPolicy();
}
