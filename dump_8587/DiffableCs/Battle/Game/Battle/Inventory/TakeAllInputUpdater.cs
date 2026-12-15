namespace Game.Battle.Inventory;

public class TakeAllInputUpdater : UpdaterPoolItem, IUpdater
{
	private int _entityId; //Field offset: 0x20
	private IInventoryModel _inventoryModel; //Field offset: 0x28
	private InputAction _takeAll; //Field offset: 0x30
	private ItemMoveModel _itemMoveModel; //Field offset: 0x38
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private NotificationError _notificationError; //Field offset: 0x48
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x50
	private PlayerClientModel _playerClientModel; //Field offset: 0x58
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x60
	private SectorDescription _sector; //Field offset: 0x68
	private readonly List<ExternalItemMoveContext> _takeItems; //Field offset: 0x70

	public TakeAllInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TakeAllInputUpdater Init(int entityId, IInventoryModel inventoryModel, InputAction takeAll, ItemMoveModel itemMoveModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, InventoryDragAndDropModel inventoryDragAndDropModel, PlayerClientModel playerClientModel, IRevealContainerModel revealContainerModel, SectorDescription sector) { }

	protected virtual void OnUpdate() { }

}

