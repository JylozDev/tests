namespace Game.Battle.Builder;

public class BuilderSlotIconUpdater : UpdaterPoolItem, IUpdater
{
	private IInventoryItemModel _model; //Field offset: 0x20
	private BuilderSlotView _view; //Field offset: 0x28
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x30

	public BuilderSlotIconUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderSlotIconUpdater Init(IInventoryItemModel model, BuilderSlotView view, InventoryItemViewDescriptions inventoryItemViewDescriptions, BuilderSlotViewDescription slotViewDescription) { }

	protected virtual void OnUpdate() { }

}

