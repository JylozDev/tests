namespace Game.Global.ModalDialog.Button;

public class ModalButtonUpdater : UpdaterPoolItem, IUpdater
{
	private ButtonModel _buttonModel; //Field offset: 0x20
	private ButtonView _buttonView; //Field offset: 0x28
	private InputAction _holdAction; //Field offset: 0x30
	private Func<Boolean> _buttonValidation; //Field offset: 0x38
	private bool _wasPressed; //Field offset: 0x40

	public ModalButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalButtonUpdater Init(ButtonModel buttonModel, ButtonView buttonView, InputAction holdAction) { }

	protected virtual void OnUpdate() { }

}

