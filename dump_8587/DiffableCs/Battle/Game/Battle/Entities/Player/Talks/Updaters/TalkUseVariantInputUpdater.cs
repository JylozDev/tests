namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkUseVariantInputUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogModel _dialogModel; //Field offset: 0x18
	private readonly TalkDialogView _view; //Field offset: 0x20
	private readonly InputModel _useInputModel; //Field offset: 0x28
	private readonly InputModel _backInputModel; //Field offset: 0x30

	public TalkUseVariantInputUpdater(TalkInternalModel model, TalkDialogModel dialogModel, TalkDialogView view, InputModel useInputModel, InputModel backInputModel) { }

	public override void Update() { }

}

