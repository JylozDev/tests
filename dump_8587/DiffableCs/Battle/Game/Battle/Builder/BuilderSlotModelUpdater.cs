namespace Game.Battle.Builder;

public class BuilderSlotModelUpdater : UpdaterPoolItem, IUpdater
{
	private BuilderSlotModel _slotModel; //Field offset: 0x20
	private InventoryModels _inventoryModels; //Field offset: 0x28
	private bool _isEmpty; //Field offset: 0x30
	private IItemMoveContext _itemMoveContext; //Field offset: 0x38
	private BuilderSlotView _view; //Field offset: 0x40

	public BuilderSlotModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderSlotModelUpdater Init(BuilderSlotModel slotModel, InventoryModels inventoryModels, IItemMoveContext itemMoveContext, BuilderSlotView view) { }

	protected virtual void OnUpdate() { }

}

