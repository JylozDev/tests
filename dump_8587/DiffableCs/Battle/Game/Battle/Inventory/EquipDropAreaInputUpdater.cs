namespace Game.Battle.Inventory;

public class EquipDropAreaInputUpdater : IUpdater
{
	private readonly EquipsUiView _equipsUiView; //Field offset: 0x10
	private readonly InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x18
	private readonly UseItemsRule _useItemsRule; //Field offset: 0x20
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly NotificationError _notificationError; //Field offset: 0x38
	private readonly ItemMoveModel _itemMoveModel; //Field offset: 0x40
	private readonly ShopSplitModel _shopSplitModel; //Field offset: 0x48

	public EquipDropAreaInputUpdater(EquipsUiView equipsUiView, InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError) { }

	private bool CanMoveOrSwap(EquipItemMoveContext equipContext, out Type errorType) { }

	public override void Update() { }

}

