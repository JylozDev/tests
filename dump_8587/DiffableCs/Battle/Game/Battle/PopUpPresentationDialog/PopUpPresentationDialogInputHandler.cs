namespace Game.Battle.PopUpPresentationDialog;

public class PopUpPresentationDialogInputHandler : IInputHandler
{
	private readonly PopUpPresentationDialogModel _dialogModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x18

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public PopUpPresentationDialogInputHandler(PopUpPresentationDialogModel dialogModel, InputActions inputActions, PopUpPresentationDialogView dialogView, IRegisterDisposable registerDisposable) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

