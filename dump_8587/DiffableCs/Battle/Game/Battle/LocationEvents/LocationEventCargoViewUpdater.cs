namespace Game.Battle.LocationEvents;

public class LocationEventCargoViewUpdater : UpdaterPoolItem, IUpdater
{
	private IUpdater _updater; //Field offset: 0x20
	private LocationEventCargoSpawnPointModel _locationEventCargoModel; //Field offset: 0x28
	private CargoView _view; //Field offset: 0x30
	private BattleModel _battleModel; //Field offset: 0x38
	private BattleScreenContent _battleScreenContent; //Field offset: 0x40
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x48
	private PingMarkerCollidersModel _pingMarkerCollidersModel; //Field offset: 0x50
	private LocationEventCargoTargetActions _targetActions; //Field offset: 0x58
	private LocationEventCargoTargetProvider _targetProvider; //Field offset: 0x60
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0x68
	private ITargetObject _targetObject; //Field offset: 0x70
	private string _debugId; //Field offset: 0x78
	private PlayerRoleDescription _playerRole; //Field offset: 0x80
	private bool _isActive; //Field offset: 0x88

	public LocationEventCargoViewUpdater() { }

	private void AddInteractions() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LocationEventCargoViewUpdater Init(LocationEventCargoSpawnPointEntityModel entityModel, CargoView view, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private void RemoveInteractions() { }

	private void SetActiveState() { }

}

