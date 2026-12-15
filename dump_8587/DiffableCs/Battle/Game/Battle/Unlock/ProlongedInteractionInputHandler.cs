namespace Game.Battle.Unlock;

public class ProlongedInteractionInputHandler : IInputHandler
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x18
	private readonly DeferredOpenModel _deferredOpenModel; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x28

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ProlongedInteractionInputHandler(BattleActions actions, BattleModel battleModel) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void Interrupt() { }

}

