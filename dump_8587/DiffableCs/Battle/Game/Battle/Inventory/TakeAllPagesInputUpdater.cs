namespace Game.Battle.Inventory;

public class TakeAllPagesInputUpdater : UpdaterPoolItem, IUpdater
{
	private ItemInventoryPaginatorModel _paginatorModel; //Field offset: 0x20
	private InputAction _takeAll; //Field offset: 0x28
	private ItemMoveModel _itemMoveModel; //Field offset: 0x30
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private NotificationError _notificationError; //Field offset: 0x40
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x48
	private PlayerClientModel _playerClientModel; //Field offset: 0x50
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x58
	private readonly List<ExternalItemMoveContext> _takeItems; //Field offset: 0x60

	public TakeAllPagesInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void FillByPage(IInventoryModel inventoryModel, int entityId) { }

	public TakeAllPagesInputUpdater Init(ItemInventoryPaginatorModel paginatorModel, InputAction takeAll, ItemMoveModel itemMoveModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, InventoryDragAndDropModel inventoryDragAndDropModel, PlayerClientModel playerClientModel, IRevealContainerModel revealContainerModel) { }

	protected virtual void OnUpdate() { }

}

