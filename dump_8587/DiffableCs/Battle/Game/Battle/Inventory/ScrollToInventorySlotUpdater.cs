namespace Game.Battle.Inventory;

public class ScrollToInventorySlotUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private IInventoryItemModel _model; //Field offset: 0x28
	private RectTransform _viewRectTransform; //Field offset: 0x30
	private ScrollRect _scrollRect; //Field offset: 0x38
	private RectTransform _viewportRect; //Field offset: 0x40
	private int _inventoryEntityId; //Field offset: 0x48
	private InventoryItemDescription _currentDescription; //Field offset: 0x50
	private BlockedEntitiesModel _blockedEntitiesModel; //Field offset: 0x58
	private bool _init; //Field offset: 0x60

	public ScrollToInventorySlotUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ScrollToInventorySlotUpdater Init(BattleModel battleModel, IInventoryItemModel model, RectTransform viewRectTransform, ScrollRect scrollRect, RectTransform scrollViewport, int inventoryEntityId, bool init) { }

	protected virtual void OnUpdate() { }

}

