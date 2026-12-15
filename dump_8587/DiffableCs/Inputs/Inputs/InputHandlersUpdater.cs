namespace Inputs;

public class InputHandlersUpdater : IUpdater
{
	private readonly LinkedList<IInputHandler> _handlers; //Field offset: 0x10

	public InputHandlersUpdater(LinkedList<IInputHandler> handlers) { }

	public override void Update() { }

}

