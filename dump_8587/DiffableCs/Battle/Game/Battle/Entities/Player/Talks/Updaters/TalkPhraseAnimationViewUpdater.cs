namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkPhraseAnimationViewUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly TalkDialogModel _dialogModel; //Field offset: 0x18
	private readonly TalkInternalModel _model; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly FaceAnimationView _faceAnimationView; //Field offset: 0x30
	private readonly TalkAnimationView _talkAnimationView; //Field offset: 0x38
	private readonly Transform _soundTransform; //Field offset: 0x40
	private readonly VoiceChatViewDescription _voiceChatViewDescription; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x50
	private bool _isMuteAround; //Field offset: 0x51
	private NpcPhrase _phrase; //Field offset: 0x58
	private IRegisterDisposable _registerDisposable; //Field offset: 0x60

	internal TalkPhraseAnimationViewUpdater(GlobalModel globalModel, TalkDialogModel dialogModel, TalkInternalModel model, GlobalScreenContent globalScreenContent, IRegisterDisposable disposable) { }

	private void Dispose() { }

	private void MuteAround() { }

	private void UnmuteAround() { }

	public override void Update() { }

}

