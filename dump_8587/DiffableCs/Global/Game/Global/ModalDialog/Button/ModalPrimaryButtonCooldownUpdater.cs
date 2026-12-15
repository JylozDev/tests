namespace Game.Global.ModalDialog.Button;

public class ModalPrimaryButtonCooldownUpdater : UpdaterPoolItem, IUpdater
{
	private ModalDialogData _modalDialogData; //Field offset: 0x20
	private TextLabel<TimeSpan> _cooldownText; //Field offset: 0x28
	private bool _isOnCooldown; //Field offset: 0x30

	public ModalPrimaryButtonCooldownUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalPrimaryButtonCooldownUpdater Init(ModalDialogData modalDialogData, TextLabel<TimeSpan> cooldownText) { }

	protected virtual void OnUpdate() { }

}

