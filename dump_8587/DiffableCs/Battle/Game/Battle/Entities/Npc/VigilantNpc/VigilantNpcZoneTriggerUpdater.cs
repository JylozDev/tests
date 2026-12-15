namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcZoneTriggerUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private BattleNpcModel _battleNpc; //Field offset: 0x20
	private VigilantNpcZoneTriggerModel _model; //Field offset: 0x28
	private PhysicsSceneModel _physicsSceneModel; //Field offset: 0x30
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38

	public VigilantNpcZoneTriggerUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcZoneTriggerUpdater Init(BattleNpcModel battleNpc, VigilantNpcZoneTriggerModel model, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

