namespace Game.Battle.Entities.Cargo.Updaters;

public class CargoViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IRegisterDisposable _registerDisposable; //Field offset: 0x28
	private UpdaterPool _updaterPool; //Field offset: 0x30
	private GlobalModel _globalModel; //Field offset: 0x38
	private BattleModel _battleModel; //Field offset: 0x40
	private BattleScreenContent _battleScreenContent; //Field offset: 0x48
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x50
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x60
	private CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x68
	private CargoEntityModel _entityModel; //Field offset: 0x70
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x78
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0x80
	private IDisposableContent<CargoView> _content; //Field offset: 0x88
	private bool _isInitialized; //Field offset: 0x90

	public CargoViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateCargo() { }

	protected virtual void Dispose() { }

	private void DisposeCargo() { }

	public CargoViewUpdater Init(CargoEntityModel entityModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

