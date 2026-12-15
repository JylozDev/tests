namespace Game.Battle.EntityModel.Building;

public class CameraViewsUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public CameraViewsUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public CameraViewsUpdater Init(BattleModel battleModel, IBuildingModel serverModel, CameraViewDescriptions cameraViewDescriptions, LocationScreenViewModel locationScreenViewModel, PhysicsSceneModel physicsSceneModel, ParticleSpawner particleSpawner, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

