namespace Game.Battle.Inputs.Keyboard;

public class KeyboardActionInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly InputAction _action; //Field offset: 0x18

	public KeyboardActionInputUpdater(InputModel inputModel, InputAction action) { }

	public override void Update() { }

}

