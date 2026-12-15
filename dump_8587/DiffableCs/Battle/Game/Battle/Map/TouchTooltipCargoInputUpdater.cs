namespace Game.Battle.Map;

public class TouchTooltipCargoInputUpdater : IUpdater
{
	private const float _tooltipPressTime = 0,25; //Field offset: 0x0
	private readonly PointerButtonsCargoModel _pointerButtonsCargoModel; //Field offset: 0x10
	private readonly TooltipModel _tooltipModel; //Field offset: 0x18

	public TouchTooltipCargoInputUpdater(PointerButtonsCargoModel pointerButtonsCargoModel, TooltipModel tooltipModel) { }

	public override void Update() { }

}

