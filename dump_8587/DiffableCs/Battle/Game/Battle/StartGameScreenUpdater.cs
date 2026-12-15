namespace Game.Battle;

public class StartGameScreenUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public StartGameScreenUpdater <>4__this; //Field offset: 0x10
		public StartGameModel startGameModel; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnNicknameSubmit>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public StartGameScreenUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetNickname>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public StartGameScreenUpdater <>4__this; //Field offset: 0x10
		public string nickname; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Func<IRegisterDisposable, LocationDescription, BattleScreenUpdater> _createBattleUpdatersMethod; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly CharacterCustomizationSceneView _characterCustomization; //Field offset: 0x20
	private readonly LocationDescription _location; //Field offset: 0x28
	private readonly GlobalModel _globalModel; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly StartGameScreenContent _startGameScreenContent; //Field offset: 0x40
	private readonly SkinCenterModel _userSkinCenterModel; //Field offset: 0x48
	private readonly IRoomConnection _userRoomConnection; //Field offset: 0x50
	private readonly IInitedModel _regionUserInitedModel; //Field offset: 0x58
	private readonly StartGameModel _startGameModel; //Field offset: 0x60
	private readonly IRegisterDisposable _disposable; //Field offset: 0x68
	private readonly ModalInputFieldModel _nicknameInputField; //Field offset: 0x70
	private readonly NicknameValidationDescription _nicknameValidationDescription; //Field offset: 0x78
	private readonly LoadingModel _loadingModel; //Field offset: 0x80
	private readonly LoadedContentScope _pendingScope; //Field offset: 0x88
	private ModalDialogData _editNicknameDataModel; //Field offset: 0x90
	private readonly List<IUpdater> _startGameUpdaters; //Field offset: 0x98
	private readonly StartGameScreenFactory _startGameScreenFactory; //Field offset: 0xA0
	private readonly SkyController _locationSkyController; //Field offset: 0xA8
	private readonly LoadScreensModel _loadScreensModel; //Field offset: 0xB0
	private BattleScreenUpdater _battleUpdaters; //Field offset: 0xB8
	private bool _inChangeNickNameProgress; //Field offset: 0xC0
	private IntroCinematicModel _introCinematicModel; //Field offset: 0xC8
	private float _currZoom; //Field offset: 0xD0
	private bool _wasLoadedBattle; //Field offset: 0xD4
	private readonly TaskCompletionSource<Boolean> _maleLoadingCompletion; //Field offset: 0xD8
	private bool _alreadyZoomed; //Field offset: 0xE0
	private bool _isDialogOpenRequested; //Field offset: 0xE1

	public StartGameScreenUpdater(Func<IRegisterDisposable, LocationDescription, BattleScreenUpdater> createBattleUpdatersMethod, InputActions inputActions, LocationDescription location, GlobalModel globalModel, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, StartGameScreenContent startGameScreenContent, UiContainersView uiContainersView, IRoomConnection userRoomConnection, IInitedModel regionUserInitedModel, IRoomConnections roomConnections, ConnectionState connectionState, StartGameModel startGameModel, IRegisterDisposable disposable, BuiltInScreenContent builtInScreenContent, GameConfig gameConfig, BattleScreenContent battleScreenContent, LoadScreensModel loadScreensModel) { }

	private bool FinalValidator(string name, out IText error) { }

	private static SkyController FindLocationSkyController(LocationViewDescription locationViewDescription) { }

	private bool NotifyValidator(string name, out IText error) { }

	private void OnConfirmAction() { }

	[AsyncStateMachine(typeof(<OnNicknameSubmit>d__36))]
	private void OnNicknameSubmit() { }

	private void SetMaleSnapshot() { }

	[AsyncStateMachine(typeof(<SetNickname>d__37))]
	private IAwaiter<Boolean> SetNickname(string nickname) { }

	public void ShowEditNickname() { }

	private void TryOpenDialog() { }

	public override void Update() { }

}

