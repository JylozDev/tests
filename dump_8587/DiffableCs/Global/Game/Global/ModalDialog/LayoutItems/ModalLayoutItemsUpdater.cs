namespace Game.Global.ModalDialog.LayoutItems;

public class ModalLayoutItemsUpdater : UpdaterPoolItem, IUpdater
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Model", "Content"})]
	private readonly List<ValueTuple`2<ModalLayoutItemModel, IDisposableContent`1<ItemLayoutDialogView>>> _items; //Field offset: 0x20
	private bool _hasPendingIcons; //Field offset: 0x28

	public ModalLayoutItemsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ModalLayoutItemsUpdater Init(ModalLayoutItemsModel model, LayoutItemsModalDialogView view, ModalDialogComponentFactory componentFactory) { }

	protected virtual void OnUpdate() { }

	private bool RefreshIcons() { }

}

