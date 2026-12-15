namespace Game.MainMenu.FutureUpdates;

public class FutureUpdatesDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x10
	private readonly FutureUpdatesDialogModel _dialogModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public FutureUpdatesDialogInputHandler(FutureUpdatesDialogModel dialogModel, GlobalUISoundModel uiSoundModel, FutureUpdatesDialogView view, InputActions inputActions) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

}

