namespace Game.Battle.SettlementBuilder.Slot;

public class CargoExchangeWorkbenchSlotUpdater : UpdaterPoolItem, IUpdater
{
	private int _cargoExchangeWorkbenchEntityId; //Field offset: 0x20
	private CargoExchangeWorkbenchSlotModel _cargoExchangeWorkbenchSlotModel; //Field offset: 0x28
	private CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel; //Field offset: 0x30
	private GlobalLocalizationKeys _localizationKeys; //Field offset: 0x38
	private GlobalModel _globalModel; //Field offset: 0x40
	private BattleModel _battleModel; //Field offset: 0x48
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x50
	private BattleScreenContent _battleScreenContent; //Field offset: 0x58
	private Transform _parent; //Field offset: 0x60
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x68
	private InputActions _inputActions; //Field offset: 0x70
	private INow _now; //Field offset: 0x78
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x80
	private InteractRaycastModel _interactRaycastModel; //Field offset: 0x88
	private UpdaterPool _updaterPool; //Field offset: 0x90
	private IUpdater _updater; //Field offset: 0x98
	private IRegisterDisposable _registerDisposable; //Field offset: 0xA0
	private CargoDescription _cargo; //Field offset: 0xA8
	private CargoViewDescription _cargoViewDescription; //Field offset: 0xB0
	private bool _isInitialized; //Field offset: 0xB8
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0xC0
	private IDisposableContent<CargoView> _content; //Field offset: 0xC8

	public CargoExchangeWorkbenchSlotUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateCargo() { }

	private void DestroyCargo() { }

	protected virtual void Dispose() { }

	public CargoExchangeWorkbenchSlotUpdater Init(int cargoExchangeWorkbenchEntityId, GlobalModel globalModel, BattleModel battleModel, CargoExchangeWorkbenchSlotModel cargoExchangeWorkbenchSlotModel, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, Transform parent, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

}

