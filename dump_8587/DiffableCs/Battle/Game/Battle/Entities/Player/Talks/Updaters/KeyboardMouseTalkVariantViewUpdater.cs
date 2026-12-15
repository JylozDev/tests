namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class KeyboardMouseTalkVariantViewUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly TalkDialogView _view; //Field offset: 0x20
	private readonly IUpdater _updaters; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Selected", "Variants"})]
	private ValueTuple<Int32, Int32> _data; //Field offset: 0x30

	public KeyboardMouseTalkVariantViewUpdater(TalkInternalModel model, GlobalUISoundModel uiSoundModel, TalkDialogView view) { }

	public override void Update() { }

}

