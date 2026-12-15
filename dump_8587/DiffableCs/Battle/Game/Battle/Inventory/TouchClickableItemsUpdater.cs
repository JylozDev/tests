namespace Game.Battle.Inventory;

public class TouchClickableItemsUpdater : UpdaterPoolItem, IUpdater
{
	private const float _tooltipPressTime = 0,25; //Field offset: 0x0
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private TooltipModel _tooltipModel; //Field offset: 0x28
	private InventoryModels _inventoryModels; //Field offset: 0x30
	private readonly FastMoveOnClick _fastMoveOnClick; //Field offset: 0x38

	public TouchClickableItemsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TouchClickableItemsUpdater Init(InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel, CurrentInventoryModel currentInventoryModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, BattleScreenContent content) { }

	protected virtual void OnUpdate() { }

}

