namespace Game.Battle.Inventory;

public class UnsetInventoryInputUpdater : IUpdater
{
	private readonly InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x10
	private readonly RectTransform _inventoryBorder; //Field offset: 0x18
	private readonly UnsetItemMoveModel _unsetItemMoveModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly Camera _uiCamera; //Field offset: 0x40
	private bool _isDragStarted; //Field offset: 0x48

	public UnsetInventoryInputUpdater(GlobalModel globalModel, BattleModel battleModel, RectTransform inventoryBorder, LocalizationKeys localizationKeys, Camera uiCamera) { }

	private bool ContainsPosition(RectTransform rectTransform, Vector3 point) { }

	public override void Update() { }

}

