namespace Game.Battle.Inventory.Tooltip;

public class TooltipUseConsumableItemButtonUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModeDescription _battleModeDescription; //Field offset: 0x20
	private TooltipModel _tooltipModel; //Field offset: 0x28
	private ItemTooltipView _itemTooltipView; //Field offset: 0x30
	private BattleCharacterModel _battleCharacterModel; //Field offset: 0x38
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x40
	private ITooltipContext _tooltipContext; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50
	private Nullable<Boolean> _cachedInteractable; //Field offset: 0x51

	public TooltipUseConsumableItemButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipUseConsumableItemButtonUpdater Init(BattleModeDescription battleModeDescription, TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView itemTooltipView, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	private bool IsActive(ITooltipContext context) { }

	private bool IsInteractable() { }

	protected virtual void OnUpdate() { }

	private bool TryGetLocalization(ITooltipContext context, out LocalizedString localizedString) { }

}

