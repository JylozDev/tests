namespace Game.Battle.Builder;

public class BuilderDropAreaInputUpdater : UpdaterPoolItem, IUpdater
{
	private BuilderSlotsModel _builderSlotsModel; //Field offset: 0x20
	private BuilderDialogView _uiView; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private NotificationError _notificationError; //Field offset: 0x40
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x48
	private ItemMoveModel _itemMoveModel; //Field offset: 0x50
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x58

	public BuilderDropAreaInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderDropAreaInputUpdater Init(BuilderSlotsModel builderSlotsModel, BuilderDialogView uiView, InventoryModels inventoryModels, InventoryIntention inventoryIntention, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, BlockedSlotsModel blockedSlotsModel) { }

	protected virtual void OnUpdate() { }

	private void UpdateSlot(BuilderSlotView view, BuilderSlotModel slotModel) { }

}

