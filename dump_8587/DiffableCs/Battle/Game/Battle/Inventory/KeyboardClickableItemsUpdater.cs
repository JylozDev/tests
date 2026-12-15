namespace Game.Battle.Inventory;

public class KeyboardClickableItemsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly FastMoveOnClick _fastMoveOnClick; //Field offset: 0x20
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private BattleActions _battleActions; //Field offset: 0x30
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private NotificationError _notificationError; //Field offset: 0x40
	private TooltipModel _tooltipModel; //Field offset: 0x48
	private InventoryModels _inventoryModels; //Field offset: 0x50
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x58
	private float _lastClickTime; //Field offset: 0x60
	private IItemMoveContext _transferHoldContext; //Field offset: 0x68
	private int _lastTransferItemCount; //Field offset: 0x70
	private readonly Queue<IItemMoveContext> _contextQueue; //Field offset: 0x78

	public KeyboardClickableItemsUpdater() { }

	private void AddFastMoveQueue(IItemMoveContext context) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardClickableItemsUpdater Init(InventoryModels inventoryModels, CurrentInventoryModel currentInventoryModel, BattleModel battleModel, BattleActions battleActions, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, BattleScreenContent content) { }

	private bool IsDeleteHoldClick(IItemMoveContext context, PointerButtonView view) { }

	private bool IsDoubleClick(PointerButtonView view) { }

	private bool IsFastMoveInventoryClick(PointerButtonView view) { }

	private bool IsTransferHoldHover(IItemMoveContext context, PointerButtonView view) { }

	protected virtual void OnUpdate() { }

	private void ShowNotification(Type errorType) { }

	private void TryCloseTooltip(IItemMoveContext context) { }

	private void TryFastMove(PlayerEntityModel player) { }

	private void TryUnsetOnClick(PlayerEntityModel player, IItemMoveContext context) { }

}

