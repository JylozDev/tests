namespace Game.Global;

public class ActionInputsUpdater : IUpdater
{
	private readonly Action<Int32> _action; //Field offset: 0x10
	private readonly InputAction[] _inputs; //Field offset: 0x18

	public ActionInputsUpdater(Action<Int32> action, InputAction[] inputs) { }

	public override void Update() { }

}

