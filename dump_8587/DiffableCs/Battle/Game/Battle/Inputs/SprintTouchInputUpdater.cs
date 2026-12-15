namespace Game.Battle.Inputs;

public class SprintTouchInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly MoveDpadView _moveDpadView; //Field offset: 0x18

	public SprintTouchInputUpdater(InputModel inputModel, MoveDpadView moveDpadView) { }

	public override void Update() { }

}

