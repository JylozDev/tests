namespace Game.Battle.Entities.Building.Updaters;

public class CameraZoneTriggerUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private CameraZoneTriggerModel _model; //Field offset: 0x20
	private PhysicsSceneModel _physicsSceneModel; //Field offset: 0x28
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30

	public CameraZoneTriggerUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public CameraZoneTriggerUpdater Init(CameraZoneTriggerModel model, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

