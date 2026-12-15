namespace Game.Battle.Inventory.Tooltip;

public class TooltipUnloadButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _tooltipView; //Field offset: 0x28
	private PlayerEntityModel _playerEntityModel; //Field offset: 0x30
	private ITooltipContext _tooltipContext; //Field offset: 0x38

	public TooltipUnloadButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipUnloadButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView tooltipView) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

