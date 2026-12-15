namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkCameraFadeUpdater : IUpdater
{
	private enum State : int
	{
		Sundown = 0,
		Night = 1,
		Dawn = 2,
		Day = 3,
	}

	private const long BlendDuration = 500; //Field offset: 0x0
	private const long DawnDuration = 250; //Field offset: 0x0
	private readonly TalkDialogView _view; //Field offset: 0x10
	private readonly TalkInternalModel _model; //Field offset: 0x18
	private readonly TalkDialogModel _dialogModel; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28
	private readonly TalkDialogSceneView _talkDialogSceneView; //Field offset: 0x30
	private readonly RuntimeNode _startNode; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly long _startTime; //Field offset: 0x48
	private readonly long _sundownStopTime; //Field offset: 0x50
	private readonly long _nightStopTime; //Field offset: 0x58
	private readonly long _dawnStopTime; //Field offset: 0x60
	private State _state; //Field offset: 0x68
	private bool _isHidden; //Field offset: 0x6C

	public TalkCameraFadeUpdater(TalkDialogView view, TalkDialogModel dialogModel, TalkViewDescriptions viewDescriptions, BattleScreenView screenView, BattleModel battleModel, TalkInternalModel model, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

	private void UpdateHiddenState() { }

}

