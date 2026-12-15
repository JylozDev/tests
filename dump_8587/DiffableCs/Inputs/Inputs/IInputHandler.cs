namespace Inputs;

public interface IInputHandler
{

	public ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 0
	}

	public InputHandlerPriority Priority
	{
		 get { } //Length: 0
	}

	public ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public InputHandlerPriority get_Priority() { }

}

