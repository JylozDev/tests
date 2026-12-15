namespace Game.Battle.Inventory.Tooltip;

public class TooltipUseButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _itemTooltipView; //Field offset: 0x28
	private UsePlate _usePlateRule; //Field offset: 0x30
	private SingleUseItem _singleUseItemRule; //Field offset: 0x38
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x40
	private CharacterCargoModel _cargoModel; //Field offset: 0x48
	private TimeModel _timeModel; //Field offset: 0x50
	private ITooltipContext _tooltipContext; //Field offset: 0x58
	private bool _isActive; //Field offset: 0x60

	public TooltipUseButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipUseButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, TimeModel timeModel, ItemTooltipView itemTooltipView) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

