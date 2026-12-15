namespace Game.Battle.Inventory;

public class InventorySlotDurabilityUpdater : UpdaterPoolItem, IUpdater
{
	private IInventoryItemModel _itemModel; //Field offset: 0x20
	private IDurabilityModel _durabilityModel; //Field offset: 0x28
	private IItemDurabilityView _view; //Field offset: 0x30
	private bool _visible; //Field offset: 0x38

	public InventorySlotDurabilityUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotDurabilityUpdater Init(IInventoryItemModel itemModel, IDurabilityModel durabilityModel, IItemDurabilityView view) { }

	protected virtual void OnUpdate() { }

}

