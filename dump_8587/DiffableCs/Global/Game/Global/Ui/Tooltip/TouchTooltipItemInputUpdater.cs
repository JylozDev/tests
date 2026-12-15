namespace Game.Global.UI.Tooltip;

public class TouchTooltipItemInputUpdater : IUpdater
{
	private const float _tooltipPressTime = 0,25; //Field offset: 0x0
	private readonly PointerButtonsItemModel _pointerButtonsItemModel; //Field offset: 0x10
	private readonly TooltipModel _tooltipModel; //Field offset: 0x18

	public TouchTooltipItemInputUpdater(PointerButtonsItemModel pointerButtonsItemModel, TooltipModel tooltipModel) { }

	public override void Update() { }

}

