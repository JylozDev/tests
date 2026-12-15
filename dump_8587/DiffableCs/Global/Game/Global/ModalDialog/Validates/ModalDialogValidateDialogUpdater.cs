namespace Game.Global.ModalDialog.Validates;

public class ModalDialogValidateDialogUpdater : UpdaterPoolItem, IUpdater
{
	private Func<Boolean> _validation; //Field offset: 0x20
	private IScreenModel _screen; //Field offset: 0x28

	public ModalDialogValidateDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalDialogValidateDialogUpdater Init(Func<Boolean> validation, IScreenModel screen) { }

	protected virtual void OnUpdate() { }

}

