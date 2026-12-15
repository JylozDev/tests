namespace Game.Battle.Entities.Player.Talks.Updaters;

public class TalkGraphCloseUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogModel _dialogModel; //Field offset: 0x18

	internal TalkGraphCloseUpdater(TalkInternalModel model, TalkDialogModel dialogModel) { }

	public override void Update() { }

}

