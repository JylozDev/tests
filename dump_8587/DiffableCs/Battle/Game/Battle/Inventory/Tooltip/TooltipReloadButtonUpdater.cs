namespace Game.Battle.Inventory.Tooltip;

public class TooltipReloadButtonUpdater : UpdaterPoolItem, IUpdater
{
	private ItemTooltipView _itemTooltipView; //Field offset: 0x20
	private UseReloadWeapon _useReloadWeapon; //Field offset: 0x28
	private CharacterCargoModel _characterCargoModel; //Field offset: 0x30
	private TooltipModel _tooltipModel; //Field offset: 0x38
	private ITooltipContext _tooltipContext; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public TooltipReloadButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipReloadButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView itemTooltipView) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

