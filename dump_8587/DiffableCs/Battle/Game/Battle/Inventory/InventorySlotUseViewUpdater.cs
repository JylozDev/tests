namespace Game.Battle.Inventory;

public class InventorySlotUseViewUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _dragModel; //Field offset: 0x20
	private SlotDropInfoView _slotDropInfoView; //Field offset: 0x28
	private UseItemDragAndDropModel _useItemDragAndDropModel; //Field offset: 0x30
	private bool _visible; //Field offset: 0x38
	private IItemMoveContext _currentHover; //Field offset: 0x40

	public InventorySlotUseViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotUseViewUpdater Init(InventoryDragAndDropModel dragModel, SlotDropInfoView slotDropInfoView, UseItemDragAndDropModel useItemDragAndDropModel) { }

	protected virtual void OnUpdate() { }

}

