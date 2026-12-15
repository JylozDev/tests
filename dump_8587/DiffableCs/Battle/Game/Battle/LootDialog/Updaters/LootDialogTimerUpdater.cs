namespace Game.Battle.LootDialog.Updaters;

public class LootDialogTimerUpdater : UpdaterPoolItem, IUpdater
{
	private INow _now; //Field offset: 0x20
	private MinSecTimerView _timerView; //Field offset: 0x28
	private long _endTs; //Field offset: 0x30

	public LootDialogTimerUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootDialogTimerUpdater Init(INow now, MinSecTimerView timerView, long endTs) { }

	protected virtual void OnUpdate() { }

}

