namespace Game.Battle.Inventory;

public class ScrollableItemsSlotUpdater : UpdaterPoolItem, IUpdater
{
	private ScrollableItemsModel _scrollableItemsModel; //Field offset: 0x20
	private ScrollRect _scrollRect; //Field offset: 0x28
	private IItemMoveContext _itemMoveContext; //Field offset: 0x30
	private IInventorySlotModel _slotModel; //Field offset: 0x38
	private float _scrollSector; //Field offset: 0x40
	private bool _isEmpty; //Field offset: 0x44

	public ScrollableItemsSlotUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ScrollableItemsSlotUpdater Init(BattleModel battleModel, ScrollRect scrollRect, IItemMoveContext itemMoveContext, IInventorySlotModel slotModel, float scrollSector) { }

	protected virtual void OnUpdate() { }

}

