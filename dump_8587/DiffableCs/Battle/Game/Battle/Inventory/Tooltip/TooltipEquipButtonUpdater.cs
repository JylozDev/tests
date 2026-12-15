namespace Game.Battle.Inventory.Tooltip;

public class TooltipEquipButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _tooltipView; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private ITooltipContext _tooltipContext; //Field offset: 0x38

	public TooltipEquipButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipEquipButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, InventoryIntention inventoryIntention) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

