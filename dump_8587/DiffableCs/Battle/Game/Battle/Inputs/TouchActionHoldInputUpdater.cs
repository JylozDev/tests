namespace Game.Battle.Inputs;

public class TouchActionHoldInputUpdater : IUpdater
{
	private readonly InputHoldModel _inputModel; //Field offset: 0x10
	private readonly HoldPointerButtonView _pointerButtonView; //Field offset: 0x18
	private bool _isTouch; //Field offset: 0x20

	public TouchActionHoldInputUpdater(InputHoldModel inputModel, HoldPointerButtonView pointerButtonView) { }

	public override void Update() { }

}

