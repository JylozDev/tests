namespace Game.Battle.Map;

internal class KeyboardMouseCargoTooltipInputUpdater : IUpdater
{
	private readonly PointerButtonsCargoModel _pointerButtonsCargoModel; //Field offset: 0x10
	private readonly TooltipModel _tooltipModel; //Field offset: 0x18
	private PointerButtonView _view; //Field offset: 0x20

	public KeyboardMouseCargoTooltipInputUpdater(PointerButtonsCargoModel pointerButtonsCargoModel, TooltipModel tooltipModel) { }

	public override void Update() { }

}

