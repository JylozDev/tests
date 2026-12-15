namespace Game.Shared;

public class ActionInputUpdater : IUpdater
{
	private readonly Action _action; //Field offset: 0x10
	private readonly InputAction _input; //Field offset: 0x18

	public ActionInputUpdater(Action action, InputAction input) { }

	public override void Update() { }

}

