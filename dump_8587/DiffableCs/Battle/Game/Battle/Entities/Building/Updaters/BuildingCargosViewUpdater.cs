namespace Game.Battle.Entities.Building.Updaters;

public class BuildingCargosViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public BuildingCargosViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuildingCargosViewUpdater Init(IBuildingModel buildingModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, LocationScreenViewModel locationScreenViewModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

