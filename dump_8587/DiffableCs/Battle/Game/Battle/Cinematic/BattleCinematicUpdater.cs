namespace Game.Battle.Cinematic;

public class BattleCinematicUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public BattleCinematicUpdater <>4__this; //Field offset: 0x10
		public IBattleUiView uiView; //Field offset: 0x18
		public LocationIntroCinematicView view; //Field offset: 0x20
		public GameObject ambienceGameObject; //Field offset: 0x28

		public <>c__DisplayClass32_0() { }

		internal bool <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly Camera _camera; //Field offset: 0x18
	private readonly CinemachineBrain _cameraBrain; //Field offset: 0x20
	private readonly InputsEnabledModel _inputsEnabledModel; //Field offset: 0x28
	private readonly InputActions _inputActions; //Field offset: 0x30
	private readonly IBattleUiView _uiView; //Field offset: 0x38
	private readonly LocationIntroCinematicView _view; //Field offset: 0x40
	private readonly Image _cinematicFade; //Field offset: 0x48
	private readonly IUpdater _locationNameUpdater; //Field offset: 0x50
	private readonly MixingCamera _gameplayCamera; //Field offset: 0x58
	private readonly GlobalModel _globalModel; //Field offset: 0x60
	private readonly StartGameModel _startGameModel; //Field offset: 0x68
	private readonly GameObject _ambienceGameObject; //Field offset: 0x70
	private readonly VoiceChatViewDescription _voiceChatViewDescription; //Field offset: 0x78
	private readonly BetterMotionBlur _motionBlur; //Field offset: 0x80
	private readonly float _motionBlurShutterSpeed; //Field offset: 0x88
	private readonly Func<Boolean> _isPresentationActive; //Field offset: 0x90
	private readonly bool _isSkippable; //Field offset: 0x98
	private bool _canHideSkipTextInfo; //Field offset: 0x99
	private bool _exitCameraPrepared; //Field offset: 0x9A
	private bool _exitCameraReleased; //Field offset: 0x9B
	private bool _hudShown; //Field offset: 0x9C
	private bool _completeIntroAfterTimeline; //Field offset: 0x9D
	private bool _inputsDisabled; //Field offset: 0x9E
	private bool _cinematicStarted; //Field offset: 0x9F
	private bool _locationNameIntroShown; //Field offset: 0xA0
	private bool _introCompleted; //Field offset: 0xA1
	private bool _skipInputEnabled; //Field offset: 0xA2
	private bool _wasSkipHintShown; //Field offset: 0xA3
	private bool _wasSkipInputPressed; //Field offset: 0xA4
	private float _locationNameIntroTimer; //Field offset: 0xA8
	private readonly LocationIntroCinematicCharacterUpdater _characterUpdater; //Field offset: 0xB0

	public BattleCinematicUpdater(GlobalModel globalModel, StartGameModel startGameModel, BattleModel battleModel, Camera camera, CinemachineBrain cameraBrain, InputsEnabledModel inputsEnabledModel, InputActions inputActions, IBattleUiView uiView, LocationIntroCinematicView view, GlobalScreenContent globalScreenContent, MixingCamera gameplayCamera, Volume scenePostProcessingVolume, GameObject ambienceGameObject, IRegisterDisposable registerDisposable) { }

	private bool CanStartCinematic() { }

	private void CompleteIntro() { }

	private void DisableSkipInput() { }

	private void EnableCrossFade(bool value) { }

	private void EnableSkipInput() { }

	private void InputDisableAll() { }

	private void InputEnableAll() { }

	private bool IsSkipInputPressed() { }

	private void OnIntoPlayableOnStopped(PlayableDirector director) { }

	private void SkipIntro() { }

	private void StartCinematic() { }

	private void SuppressMotionBlur(bool value) { }

	public override void Update() { }

	private void UpdatePersonalInformation() { }

	private void UpdateSkip() { }

}

