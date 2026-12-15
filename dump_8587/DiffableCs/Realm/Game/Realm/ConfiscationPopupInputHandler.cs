namespace Game.Realm;

public class ConfiscationPopupInputHandler : IInputHandler
{
	private readonly ConfiscationModel _confiscationModel; //Field offset: 0x10
	private readonly ConfiscationPopupModel _confiscationPopupModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x20

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ConfiscationPopupInputHandler(ConfiscationModel confiscationModel, ConfiscationPopupModel confiscationPopupModel, InputActions inputActions, HoldPointerButtonView pointerButtonView) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

