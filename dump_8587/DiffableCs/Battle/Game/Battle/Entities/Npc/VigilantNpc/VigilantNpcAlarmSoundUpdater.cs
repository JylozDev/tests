namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcAlarmSoundUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private BattleNpcModel _battleNpc; //Field offset: 0x20
	private VigilantNpcView _view; //Field offset: 0x28
	private NpcViewDescriptions _npcViewDescriptions; //Field offset: 0x30
	[CanBeNull]
	private VigilantNpcStateDescription _currentState; //Field offset: 0x38

	public VigilantNpcAlarmSoundUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcAlarmSoundUpdater Init(BattleNpcModel battleNpc, VigilantNpcView view, NpcViewDescriptions npcViewDescriptions) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void StopSounds() { }

}

