namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcsColliderDeadUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private BattleNpcModel _battleNpcModel; //Field offset: 0x20
	private NpcView _npcView; //Field offset: 0x28

	public VigilantNpcsColliderDeadUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcsColliderDeadUpdater Init(BattleNpcModel battleNpcModel, NpcView npcView) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

