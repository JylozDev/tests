namespace Game.Battle.Entities.Player.Talks;

internal class TouchTalkDialogInputHandler : IInputHandler
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogView _view; //Field offset: 0x18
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

	public TouchTalkDialogInputHandler(TalkInternalModel model, TalkDialogModel dialogModel, BattleModel battleModel, TalkDialogView view) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void SkipTalk() { }

}

