namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcsColliderUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private BattleNpcModel _battleNpc; //Field offset: 0x20
	private PhysicsSceneModel _physicsSceneModel; //Field offset: 0x28
	private bool _isAware; //Field offset: 0x30

	public VigilantNpcsColliderUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcsColliderUpdater Init(BattleNpcModel battleNpc, PhysicsSceneModel physicsSceneModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

