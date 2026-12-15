namespace Game.Global.ModalDialog.Countdown;

public class ModalCountdownUpdater : UpdaterPoolItem, IUpdater
{
	private ModalCountdownModel _modalCountdownModel; //Field offset: 0x20
	private ModalCountdownView _modalCountdownView; //Field offset: 0x28
	private long _timeLeft; //Field offset: 0x30

	public ModalCountdownUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalCountdownUpdater Init(ModalCountdownModel modalCountdownModel, ModalCountdownView modalCountdownView) { }

	protected virtual void OnUpdate() { }

}

