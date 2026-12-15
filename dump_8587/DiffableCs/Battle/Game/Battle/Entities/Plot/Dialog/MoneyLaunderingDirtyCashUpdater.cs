namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingDirtyCashUpdater : UpdaterPoolItem, IUpdater
{
	private MoneyLaunderingConversionView _view; //Field offset: 0x20
	private InventoryDragAndDropModel _dragDrop; //Field offset: 0x28
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x30
	private bool _isDragStarted; //Field offset: 0x38

	public MoneyLaunderingDirtyCashUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingDirtyCashUpdater Init(MoneyLaunderingConversionView view, InventoryDragAndDropModel dragDrop, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel) { }

	protected virtual void OnUpdate() { }

}

