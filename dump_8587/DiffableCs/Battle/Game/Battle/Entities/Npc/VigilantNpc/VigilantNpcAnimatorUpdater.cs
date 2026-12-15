namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcAnimatorUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private BattleNpcModel _battleNpc; //Field offset: 0x20
	private VigilantNpcView _view; //Field offset: 0x28
	private VigilantNpcStateDescription _oldState; //Field offset: 0x30

	public VigilantNpcAnimatorUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcAnimatorUpdater Init(BattleNpcModel battleNpc, VigilantNpcView view) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

