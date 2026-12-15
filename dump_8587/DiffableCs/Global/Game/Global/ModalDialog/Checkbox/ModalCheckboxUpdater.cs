namespace Game.Global.ModalDialog.Checkbox;

public class ModalCheckboxUpdater : UpdaterPoolItem, IUpdater
{
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private ModalCheckboxModel _modalCheckboxModel; //Field offset: 0x28
	private ToggleStateView _toggleView; //Field offset: 0x30
	private bool _isCheckboxActive; //Field offset: 0x38

	public ModalCheckboxUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalCheckboxUpdater Init(GlobalUISoundModel uiSoundModel, ModalCheckboxModel modalCheckboxModel, ToggleStateView toggleView) { }

	protected virtual void OnUpdate() { }

}

