namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchSlotWithCargoUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x28
	private ITargetObject _targetObject; //Field offset: 0x30
	private ITargetProvider _targetProvider; //Field offset: 0x38
	private CargoSlotView _cargoSlot; //Field offset: 0x40

	public CargoOpenWorkbenchSlotWithCargoUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoOpenWorkbenchSlotWithCargoUpdater Init(int slotEntityId, int slotInventoryEntityId, CargoOpenWorkbenchSlotModel slot, BattleModel battle, GlobalLocalizationKeys localizationKeys, CargoView view, CargoSlotView cargoSlot, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalModel global, IRoomConnection battleRoomConnection, ITargetSubsystem targetSubsystem, InputActions inputActions, CargoWorkbenchTypeDescription workbenchType, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

