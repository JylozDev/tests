namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkSelectVariantInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly PointerButtonView _button; //Field offset: 0x18
	private readonly TalkInternalModel _model; //Field offset: 0x20
	private readonly TalkDialogModel _dialogModel; //Field offset: 0x28
	private readonly int _buttonIndex; //Field offset: 0x30
	private readonly PointerTriggerMode _triggerMode; //Field offset: 0x34
	private bool _isTriggered; //Field offset: 0x38

	public TalkSelectVariantInputUpdater(InputModel inputModel, PointerButtonView button, TalkInternalModel model, TalkDialogModel dialogModel, int buttonIndex, PointerTriggerMode triggerMode) { }

	private bool ConsumeClicked(PointerButtonView button) { }

	public override void Update() { }

}

