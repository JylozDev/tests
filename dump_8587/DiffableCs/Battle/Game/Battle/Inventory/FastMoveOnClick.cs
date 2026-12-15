namespace Game.Battle.Inventory;

public class FastMoveOnClick
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x18
	private InventoryModels _inventoryModels; //Field offset: 0x20
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private NotificationError _notificationError; //Field offset: 0x30
	private LocalizationKeys _localization; //Field offset: 0x38
	private TooltipModel _tooltipModel; //Field offset: 0x40
	private IItemMoveContext _lastSentContext; //Field offset: 0x48
	private InventoryItemDescription _lastSentItem; //Field offset: 0x50
	private int _lastSentItemCount; //Field offset: 0x58

	public bool HasLastSentContext
	{
		 get { } //Length: 9
	}

	public FastMoveOnClick() { }

	public void Clear() { }

	private void DiscardTooltip() { }

	public void FastMove(IItemMoveContext context) { }

	public bool get_HasLastSentContext() { }

	public void Init(IBattleEntitiesModel battleEntitiesModel, CurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, LocalizationKeys localization, TooltipModel tooltipModel) { }

	public bool IsLastSent(IItemMoveContext context) { }

	private void ShowNotification(Type errorType) { }

	public void TryRepeatLastFastMove(BlockedSlotsModel blockedSlotsModel) { }

}

