namespace Game.Global.ModalDialog;

public class InvokeCloseClickOnDisposableUpdater : IUpdater
{
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x10
	private readonly ModalDialogData _modalDialogData; //Field offset: 0x18
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x20
	private bool _closeClickInvoked; //Field offset: 0x28

	public InvokeCloseClickOnDisposableUpdater(ModalDialogModel modalDialogModel, ModalDialogData modalDialogData, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

