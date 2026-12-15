namespace Game.Battle.CarUpgrades;

public class CarUpgradesHolderDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel; //Field offset: 0x28
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x30
	private PlayerBattleModel _playerBattleModel; //Field offset: 0x38
	private CarUpgradesHolderTypeDescription _holderType; //Field offset: 0x40
	private IDisposable _hoodUIDisposableContent; //Field offset: 0x48
	private bool _isHolderOpened; //Field offset: 0x50

	public CarUpgradesHolderDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CarUpgradesHolderDialogUpdater Init(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, UpdaterPool updaterPool, int vehicleId, CarSkinViewDescriptions carSkinViewDescriptions, InventoryDialogModel inventoryDialogModel, List<IUpdater> mainInputUpdaters, Transform canvasParent, CarUpgradesHolderTypeDescription holderType, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

