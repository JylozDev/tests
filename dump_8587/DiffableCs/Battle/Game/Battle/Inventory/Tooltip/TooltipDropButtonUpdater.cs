namespace Game.Battle.Inventory.Tooltip;

public class TooltipDropButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _itemTooltipView; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x38
	private ITooltipContext _tooltipContext; //Field offset: 0x40

	public TooltipDropButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipDropButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView itemTooltipView) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

