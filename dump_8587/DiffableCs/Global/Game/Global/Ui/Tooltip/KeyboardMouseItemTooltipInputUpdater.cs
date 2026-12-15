namespace Game.Global.UI.Tooltip;

public class KeyboardMouseItemTooltipInputUpdater : IUpdater
{
	private readonly PointerButtonsItemModel _pointerButtonsItemModel; //Field offset: 0x10
	private readonly TooltipModel _tooltipModel; //Field offset: 0x18
	private PointerButtonView _view; //Field offset: 0x20

	public KeyboardMouseItemTooltipInputUpdater(PointerButtonsItemModel pointerButtonsItemModel, TooltipModel tooltipModel) { }

	public override void Update() { }

}

