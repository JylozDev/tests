namespace Game.Battle.Inventory;

public class InventoryTooltipButtonsUpdater : IUpdater
{
	private readonly ItemSplitModel _itemSplitModel; //Field offset: 0x10
	private readonly ItemMoveModel _itemMoveModel; //Field offset: 0x18
	private readonly InventorySelectedModel _inventorySelectedModel; //Field offset: 0x20
	private readonly CurrentInventoryModel _currentInventoryModel; //Field offset: 0x28
	private readonly UseItemsRule _useItemsRule; //Field offset: 0x30
	private readonly ShopSplitModel _shopSplitModel; //Field offset: 0x38
	private readonly IUpdater _updater; //Field offset: 0x40
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x48
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x50
	private readonly IScreenModel _inventoryScreenModel; //Field offset: 0x58
	private readonly TooltipModel _tooltipModel; //Field offset: 0x60
	private readonly PlayerEntityModel _player; //Field offset: 0x68
	private readonly UnlockRequirementItemPositionModel _unlockRequirementItemPositionModel; //Field offset: 0x70
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x78
	private readonly UnsetItemMoveModel _unsetItemMoveModel; //Field offset: 0x80
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x88
	private readonly VendorTreeDialogModel _vendorTreeDialogModel; //Field offset: 0x90
	private readonly InventoryModels _inventoryModels; //Field offset: 0x98
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0xA0
	private readonly RealmVersion _realmVersion; //Field offset: 0xA8

	public InventoryTooltipButtonsUpdater(BattleModel battleModel, GlobalModel globalModel, InventoryModels inventoryModels, CurrentInventoryModel currentInventoryModel, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, IScreenModel inventoryScreenModel, PlayerEntityModel player) { }

	private void OnBuyButtonClicked() { }

	private void OnDropButtonClicked() { }

	private void OnEquipUnequipButtonClicked() { }

	private void OnFindInVendorClicked() { }

	private void OnFindMapClicked() { }

	private void OnMoveButtonClicked() { }

	private void OnReloadButtonClicked() { }

	private void OnSellButtonClicked() { }

	private void OnSplitButtonClicked() { }

	private void OnUnloadButtonClicked() { }

	private void OnUseButtonClicked() { }

	private void OnUseConsumableItemClicked() { }

	public override void Update() { }

}

