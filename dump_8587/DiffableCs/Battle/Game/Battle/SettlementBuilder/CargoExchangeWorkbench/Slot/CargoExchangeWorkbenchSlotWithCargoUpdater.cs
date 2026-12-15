namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench.Slot;

public class CargoExchangeWorkbenchSlotWithCargoUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x28
	private ITargetObject _targetObject; //Field offset: 0x30
	private ITargetProvider _targetProvider; //Field offset: 0x38
	private CargoSlotView _cargoSlot; //Field offset: 0x40

	public CargoExchangeWorkbenchSlotWithCargoUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoExchangeWorkbenchSlotWithCargoUpdater Init(int cargoExchangeWorkbenchEntityId, int slotEntityId, CargoExchangeWorkbenchSlotModel slotModel, BattleModel battleModel, CargoView view, CargoSlotView cargoSlot, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, GlobalModel globalModel, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, INow now, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

