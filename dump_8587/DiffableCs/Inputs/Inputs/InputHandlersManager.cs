namespace Inputs;

public class InputHandlersManager
{
	private readonly LinkedList<IInputHandler> _handlers; //Field offset: 0x10

	public InputHandlersManager(LinkedList<IInputHandler> handlers) { }

	public void Add(IInputHandler handler) { }

	public bool HasHandlerAbove(InputHandlerPriority priority) { }

	public bool IsMaskBlockedAbove(InputMask mask, InputHandlerPriority priority) { }

	public void Remove(IInputHandler handler) { }

}

