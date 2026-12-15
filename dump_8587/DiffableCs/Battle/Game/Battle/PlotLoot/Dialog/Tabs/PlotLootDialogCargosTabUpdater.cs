namespace Game.Battle.PlotLoot.Dialog.Tabs;

public class PlotLootDialogCargosTabUpdater : UpdaterPoolItem, IUpdater
{
	private PlotLootDialogModel _model; //Field offset: 0x20
	private GlobalModel _globalModel; //Field offset: 0x28
	private BattleModel _battleModel; //Field offset: 0x30
	private BattleScreenContent _screenContent; //Field offset: 0x38
	private PlotLootDialogView _view; //Field offset: 0x40
	private UpdaterPool _updaterPool; //Field offset: 0x48
	private readonly List<IUpdater> _updater; //Field offset: 0x50
	private readonly List<IUpdater> _dynamicUpdater; //Field offset: 0x58
	private IRegisterDisposable _dynamicDisposable; //Field offset: 0x60
	private int _currentPageIndex; //Field offset: 0x68

	public PlotLootDialogCargosTabUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateDynamicUpdaters() { }

	protected virtual void Dispose() { }

	public PlotLootDialogCargosTabUpdater Init(IDataModel inventoryDataModel, PlotLootDialogModel model, GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent screenContent, PlotLootDialogView view, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

