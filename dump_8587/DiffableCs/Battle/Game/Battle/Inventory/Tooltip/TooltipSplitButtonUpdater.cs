namespace Game.Battle.Inventory.Tooltip;

public class TooltipSplitButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _itemTooltipView; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private ITooltipContext _tooltipContext; //Field offset: 0x38

	public TooltipSplitButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipSplitButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView itemTooltipView, InventoryIntention inventoryIntention) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

