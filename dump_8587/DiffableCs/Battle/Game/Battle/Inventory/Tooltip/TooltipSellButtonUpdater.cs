namespace Game.Battle.Inventory.Tooltip;

public class TooltipSellButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private ItemTooltipView _itemTooltipView; //Field offset: 0x38
	private ITooltipContext _tooltipContext; //Field offset: 0x40

	public TooltipSellButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipSellButtonUpdater Init(TooltipModel tooltipModel, CurrentInventoryModel currentInventoryModel, InventoryIntention inventoryIntention, ItemTooltipView itemTooltipView) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

