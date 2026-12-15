namespace Game.Battle.PlotLoot.Dialog.Tabs;

public class PlotLootDialogItemsTabUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _dynamicUpdater; //Field offset: 0x20
	private readonly CompositeUpdater _dynamicInputUpdater; //Field offset: 0x28
	private readonly List<IUpdater> _dynamicInputUpdaterList; //Field offset: 0x30
	private PlotLoot _currentInventoryModel; //Field offset: 0x38
	private PlotLootDialogModel _model; //Field offset: 0x40
	private BattleModel _battleModel; //Field offset: 0x48
	private BattleScreenContent _battleScreenContent; //Field offset: 0x50
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x58
	private UpdaterPool _updaterPool; //Field offset: 0x60
	private InventoryScreenContent _inventoryScreenContent; //Field offset: 0x68
	private PlotLootDialogView _view; //Field offset: 0x70
	private Camera _uiCamera; //Field offset: 0x78
	private List<IUpdater> _mainInputUpdaters; //Field offset: 0x80
	private IUpdater _updater; //Field offset: 0x88
	private IRegisterDisposable _registerDisposable; //Field offset: 0x90
	private IRegisterDisposable _ownDisposable; //Field offset: 0x98
	private int _currentPageIndex; //Field offset: 0xA0
	private BattleActions _actions; //Field offset: 0xA8
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0xB0
	private TooltipMiniModel _tooltipMiniModel; //Field offset: 0xB8

	public PlotLootDialogItemsTabUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateDynamicUpdaters() { }

	protected virtual void Dispose() { }

	public PlotLootDialogItemsTabUpdater Init(PlotLoot currentInventoryModel, IDataModel inventoryDataModel, PlotLootDialogModel model, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, InventoryScreenContent inventoryScreenContent, InputActions inputActions, PlotLootDialogView view, Camera uiCamera, List<IUpdater> mainInputUpdaters) { }

	protected virtual void OnUpdate() { }

}

