namespace Game.Battle.Inventory;

public class PocketDropAreaInputUpdater : IUpdater
{
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x10
	private readonly PocketsUiView _pocketsUiView; //Field offset: 0x18
	private readonly InventoryDragAndDropModel _inventoryDragModel; //Field offset: 0x20
	private readonly BattleActions _battleActions; //Field offset: 0x28
	private readonly ItemSplitModel _itemSplitModel; //Field offset: 0x30
	private readonly InventorySelectedModel _inventorySelectedModel; //Field offset: 0x38
	private readonly ItemMoveModel _itemMoveModel; //Field offset: 0x40
	private readonly ShopSplitModel _shopSplitModel; //Field offset: 0x48
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x50
	private readonly NotificationError _notificationError; //Field offset: 0x58

	public PocketDropAreaInputUpdater(InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, PocketsUiView pocketsUiView, BattleActions battleActions, PersonalNotificationModel personalNotificationModel, NotificationError notificationError) { }

	public override void Update() { }

}

