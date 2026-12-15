namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkSelectMouseKeyboardVariantInputUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogView _view; //Field offset: 0x18
	private readonly BattleActions _inputActions; //Field offset: 0x20

	public TalkSelectMouseKeyboardVariantInputUpdater(TalkInternalModel model, TalkDialogView view, BattleActions inputActions) { }

	public override void Update() { }

}

