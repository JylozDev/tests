namespace Game.Global.TooltipMini;

public class TooltipMiniVisibilityViewUpdater : IUpdater
{
	private readonly SlotTooltipMiniView _tooltipView; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly TooltipMiniModel _tooltipModel; //Field offset: 0x20
	private bool _isOpen; //Field offset: 0x28

	public TooltipMiniVisibilityViewUpdater(SlotTooltipMiniView tooltipView, GlobalUISoundModel uiSoundModel, TooltipMiniModel tooltipModel) { }

	public override void Update() { }

}

