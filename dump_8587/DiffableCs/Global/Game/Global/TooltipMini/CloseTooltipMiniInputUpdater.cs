namespace Game.Global.TooltipMini;

public class CloseTooltipMiniInputUpdater : IUpdater
{
	private readonly TooltipMiniModel _tooltipModel; //Field offset: 0x10
	private readonly SlotTooltipMiniView _tooltipView; //Field offset: 0x18
	private readonly InputActions _inputActions; //Field offset: 0x20

	public CloseTooltipMiniInputUpdater(TooltipMiniModel tooltipModel, SlotTooltipMiniView tooltipView, InputActions inputActions) { }

	public override void Update() { }

}

