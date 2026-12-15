namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkGraphNpcContextUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogView _view; //Field offset: 0x18

	public TalkGraphNpcContextUpdater(TalkInternalModel model, TalkDialogView view) { }

	public override void Update() { }

}

