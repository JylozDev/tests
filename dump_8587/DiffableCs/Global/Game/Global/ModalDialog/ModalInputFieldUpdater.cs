namespace Game.Global.ModalDialog;

public class ModalInputFieldUpdater : UpdaterPoolItem, IUpdater
{
	private InputFieldWithErrorView _view; //Field offset: 0x20
	private ModalInputFieldModel _model; //Field offset: 0x28
	private bool _setValidator; //Field offset: 0x30
	private string _prevStr; //Field offset: 0x38

	private bool IsFocused
	{
		private get { } //Length: 38
	}

	public ModalInputFieldUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private bool get_IsFocused() { }

	private InputFieldState GetState() { }

	public ModalInputFieldUpdater Init(ModalInputFieldModel model, InputFieldWithErrorView view) { }

	protected virtual void OnUpdate() { }

	private void RefreshValue() { }

	private void Validate() { }

}

