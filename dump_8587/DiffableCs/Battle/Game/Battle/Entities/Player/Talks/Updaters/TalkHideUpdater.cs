namespace Game.Battle.Entities.Player.Talks.Updaters;

public class TalkHideUpdater : IUpdater
{
	private readonly TalkDialogModel _talkDialogModel; //Field offset: 0x10
	private readonly TalkInternalModel _talkInternalModel; //Field offset: 0x18
	private readonly TalkDialogView _view; //Field offset: 0x20
	private bool _isHidden; //Field offset: 0x28

	internal TalkHideUpdater(TalkDialogModel talkDialogModel, TalkInternalModel talkInternalModel, TalkDialogView view) { }

	public override void Update() { }

}

