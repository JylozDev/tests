namespace Game.Global.BattlePass;

public class BattlePassRewardTooltipInputUpdater : IUpdater
{
	private readonly TooltipModel _tooltipModel; //Field offset: 0x10
	private readonly Func<Boolean> _isScrolling; //Field offset: 0x18
	private readonly InputAction _clickAction; //Field offset: 0x20
	private readonly bool _isHoverMode; //Field offset: 0x28
	private readonly IUpdater _inputUpdater; //Field offset: 0x30

	public BattlePassRewardTooltipInputUpdater(PointerButtonsItemModel tooltipItems, TooltipModel tooltipModel, Func<Boolean> isScrolling, TriggerMode triggerMode, InputAction clickAction) { }

	private bool IsBlocked() { }

	public override void Update() { }

}

