namespace Game.Battle.Inventory.Tooltip;

public class TooltipFindButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _itemTooltipView; //Field offset: 0x28
	private UnlockRequirementItemPositionModel _unlockRequirementItemPositionModel; //Field offset: 0x30
	private ITooltipContext _tooltipContext; //Field offset: 0x38

	public TooltipFindButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipFindButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView itemTooltipView, UnlockRequirementItemPositionModel unlockRequirementItemPositionModel) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

