namespace Game.Battle.Entities.Building.Updaters;

public class RandomBuildingCargoViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20
	private BuildingRandomCargoModel _cargoModel; //Field offset: 0x28
	private BattleModel _battle; //Field offset: 0x30
	private GlobalModel _global; //Field offset: 0x38
	private LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x40
	private int _entityId; //Field offset: 0x48
	private BattleScreenContent _screenContent; //Field offset: 0x50
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x60
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x68
	private UpdaterPool _updaterPool; //Field offset: 0x70
	private IRegisterDisposable _disposable; //Field offset: 0x78
	private CargoDescription _cargo; //Field offset: 0x80
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x88
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0x90
	private IDisposableContent<CargoView> _content; //Field offset: 0x98
	private bool _isInitialized; //Field offset: 0xA0

	public RandomBuildingCargoViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	private void CreateCargo() { }

	protected virtual void Dispose() { }

	private void DisposeCargo() { }

	public RandomBuildingCargoViewUpdater Init(BuildingRandomCargoModel cargoModel, CrouchStandUpModel crouchStandUpModel, BattleModel battle, GlobalModel global, LocationScreenViewModel locationScreenViewModel, BattleScreenContent screenContent, ITargetSubsystem targetSubsystem, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

