namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchSlotUpdater : UpdaterPoolItem, IUpdater
{
	private CargoOpenWorkbenchSlotModel _cargoOpenWorkbenchSlotModel; //Field offset: 0x20
	private GlobalLocalizationKeys _localizationKeys; //Field offset: 0x28
	private GlobalModel _globalModel; //Field offset: 0x30
	private BattleModel _battleModel; //Field offset: 0x38
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private BattleScreenContent _battleScreenContent; //Field offset: 0x48
	private IRoomConnection _battleRoomConnection; //Field offset: 0x50
	private CargoOpenWorkbenchView _workbenchView; //Field offset: 0x58
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x60
	private CargoOpenWorkbenchModel _cargoOpenWorkbenchModel; //Field offset: 0x68
	private InputActions _inputActions; //Field offset: 0x70
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x78
	private CargoWorkbenchTypeDescription _workbenchType; //Field offset: 0x80
	private InteractRaycastModel _interactRaycastModel; //Field offset: 0x88
	private UpdaterPool _updaterPool; //Field offset: 0x90
	private IUpdater _updater; //Field offset: 0x98
	private IRegisterDisposable _registerDisposable; //Field offset: 0xA0
	private CargoDescription _cargo; //Field offset: 0xA8
	private CargoViewDescription _cargoViewDescription; //Field offset: 0xB0
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0xB8
	private IDisposableContent<CargoView> _content; //Field offset: 0xC0
	private bool _isInitialized; //Field offset: 0xC8

	public CargoOpenWorkbenchSlotUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateCargo() { }

	private void DestroyCargo() { }

	protected virtual void Dispose() { }

	public CargoOpenWorkbenchSlotUpdater Init(CargoOpenWorkbenchSlotModel cargoOpenWorkbenchSlotModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, CargoOpenWorkbenchView workbenchView, ITargetSubsystem targetSubsystem, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, InputActions inputActions, CargoWorkbenchTypeDescription workbenchType, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

}

