namespace Game.Global.UI.Tooltip;

public class TooltipViewUpdater : BaseTooltipViewUpdater
{
	private ITooltipContextAdapter _adapter; //Field offset: 0x60
	private SimpleInventoryTooltipContextAdapter _simpleInventoryContextAdapter; //Field offset: 0x68
	private SimpleTooltipContextAdapter _simpleContextAdapter; //Field offset: 0x70

	public TooltipViewUpdater() { }

	protected virtual void Dispose() { }

	public TooltipViewUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, InputAction splitInputAction, GlobalScreenContent globalScreenContent) { }

	protected virtual void OnUpdate() { }

}

