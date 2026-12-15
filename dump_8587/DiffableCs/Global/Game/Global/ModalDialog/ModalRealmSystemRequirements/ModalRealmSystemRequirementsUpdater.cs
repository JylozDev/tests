namespace Game.Global.ModalDialog.ModalRealmSystemRequirements;

public class ModalRealmSystemRequirementsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IDisposableContent`1<RealmRequirementView>> _rows; //Field offset: 0x20
	private ModalRealmSystemRequirementsModel _model; //Field offset: 0x28
	private GlobalModel _globalModel; //Field offset: 0x30

	public ModalRealmSystemRequirementsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalRealmSystemRequirementsUpdater Init(ModalRealmSystemRequirementsModel model, GlobalModel globalModel, ModalDialogComponentFactory modalDialogComponentFactory, RectTransform container) { }

	protected virtual void OnUpdate() { }

}

