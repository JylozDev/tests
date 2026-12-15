namespace Game.Battle.Inventory.Tooltip;

public class TooltipFindInVendorButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x28
	private ItemTooltipView _itemTooltipView; //Field offset: 0x30
	private BlockedSlotsModel _lockedTraderItemByVendorTree; //Field offset: 0x38
	private ITooltipContext _tooltipContext; //Field offset: 0x40

	public TooltipFindInVendorButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipFindInVendorButtonUpdater Init(TooltipModel tooltipModel, CurrentInventoryModel currentInventoryModel, ItemTooltipView itemTooltipView, BlockedSlotsModel lockedTraderItemByVendorTree) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

