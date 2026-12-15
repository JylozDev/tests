namespace Game.Battle.Entities.Player.Talks;

internal class KeyboardMouseTalkDialogInputHandler : IInputHandler
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogModel _dialogModel; //Field offset: 0x18
	private readonly TalkDialogView _view; //Field offset: 0x20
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

	public KeyboardMouseTalkDialogInputHandler(TalkInternalModel model, TalkDialogModel dialogModel, BattleModel battleModel, InputActions inputActions, TalkDialogView view) { }

	private void CloseTalk() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void SkipTalk() { }

}

