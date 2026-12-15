namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkGraphPlayerContextUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogView _view; //Field offset: 0x18
	private readonly TalkLocalizationKeys _localizationKeys; //Field offset: 0x20
	private readonly UseHintViewDescription _useHintViewDescription; //Field offset: 0x28

	public TalkGraphPlayerContextUpdater(TalkInternalModel model, BattleScreenContent battleScreenContent, TalkDialogView view) { }

	private IconHintEnum GetIconHint(PlayerContextNode playerContextNode) { }

	public override void Update() { }

}

