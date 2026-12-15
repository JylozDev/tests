namespace Game.Global;

public class ActionReleasedInputUpdater : IUpdater
{
	private readonly Action _action; //Field offset: 0x10
	private readonly InputAction _input; //Field offset: 0x18

	public ActionReleasedInputUpdater(Action action, InputAction input) { }

	public override void Update() { }

}

