namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkGraphViewUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18

	public TalkGraphViewUpdater(TalkInternalModel model, BattleScreenContent battleScreenContent, TalkDialogView view) { }

	public override void Update() { }

}

