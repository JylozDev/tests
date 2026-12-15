namespace Game.Battle.Entities.Building.Updaters;

public class StaticBuildingCargoViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x28
	private ITargetObject _targetObject; //Field offset: 0x30
	private ITargetProvider _targetProvider; //Field offset: 0x38
	private LocationCargoView _view; //Field offset: 0x40
	private bool _isInit; //Field offset: 0x48

	public StaticBuildingCargoViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public StaticBuildingCargoViewUpdater Init(BuildingStaticCargoModel cargoModel, LocationScreenViewModel locationScreenViewModel, BattleModel battleModel, GlobalModel globalModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, CrouchStandUpModel crouchStandUpModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

