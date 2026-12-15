namespace Game.Global.SettingsDialog;

public class ToggleLMBInclusionOnHoveringButtonsDuringRebindingOperationUpdater : UpdaterPoolItem, IUpdater
{
	private InputActionBinder _inputActionBinder; //Field offset: 0x20
	private ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private bool _isHovering; //Field offset: 0x30

	public ToggleLMBInclusionOnHoveringButtonsDuringRebindingOperationUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ToggleLMBInclusionOnHoveringButtonsDuringRebindingOperationUpdater Init(InputActionBinder inputActionBinder, ModalDialogModel modalDialogModel) { }

	protected virtual void OnUpdate() { }

}

