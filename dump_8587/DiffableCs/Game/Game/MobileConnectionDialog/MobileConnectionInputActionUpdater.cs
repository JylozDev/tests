namespace Game.MobileConnectionDialog;

public class MobileConnectionInputActionUpdater : IInputHandler
{
	private readonly MobileConnectionDialogModel _model; //Field offset: 0x10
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

	public MobileConnectionInputActionUpdater(MobileConnectionDialogModel model, MobileConnectionDialogView view) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnCancelButtonClicked() { }

	private void OnOkButtonClicked() { }

}

