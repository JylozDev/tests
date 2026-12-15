namespace Game.Battle.Inventory.Pages;

public class CargoPagesInventoryUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _dynamicUpdater; //Field offset: 0x20
	private CargoInventoryPaginatorModel _model; //Field offset: 0x28
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private BattleScreenContent _screenContent; //Field offset: 0x38
	private CargoInventoryTabView _cargosView; //Field offset: 0x40
	private UpdaterPool _updaterPool; //Field offset: 0x48
	private IRegisterDisposable _pageDisposable; //Field offset: 0x50
	private int _currentPage; //Field offset: 0x58

	public CargoPagesInventoryUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateSlotUpdaters() { }

	protected virtual void Dispose() { }

	public CargoPagesInventoryUpdater Init(CargoInventoryPaginatorModel model, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent screenContent, CargoInventoryTabView cargoCellsView, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

}

