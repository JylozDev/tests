namespace Game.Battle.Observer;

public class BattleObserverInputHandler : IInputHandler
{
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x10

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public BattleObserverInputHandler(ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

