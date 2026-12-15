namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockAnimationSceneUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public TattooUnlockAnimationSceneUpdater <>4__this; //Field offset: 0x10
		public Scene activeScene; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <LoadSubsegmentMask>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TattooUnlockAnimationSceneUpdater <>4__this; //Field offset: 0x20
		private NotInstantiateLoadedContent<Texture2D> <mask>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenBlackScreen>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TattooUnlockAnimationSceneUpdater <>4__this; //Field offset: 0x28
		private ISkinLoadingModel <customizationLoadingModel>5__2; //Field offset: 0x30
		private YieldAwaiter <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartAnimation>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TattooUnlockAnimationSceneUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _showDialogTimeSeconds = 5,75; //Field offset: 0x0
	private readonly TattooUnlockDialogView _view; //Field offset: 0x10
	private readonly TattooUnlockDialogModel _dialogModel; //Field offset: 0x18
	private readonly ImprisonmentAwardClaimStateModel _claimStateModel; //Field offset: 0x20
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x28
	private readonly TutorialModel _tutorialModel; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly SceneContent<TattooUnlockSceneView> _tattooUnlockScene; //Field offset: 0x40
	private readonly TattooUnlockSceneView _tattooUnlockSceneView; //Field offset: 0x48
	private NotInstantiateLoadedContent<Texture2D> _subsegmentMask; //Field offset: 0x50
	private bool _isDisposed; //Field offset: 0x58

	public TattooUnlockAnimationSceneUpdater(TattooUnlockDialogView view, GlobalModel globalModel, GlobalScreenContent globalScreenContent, SceneContent<TattooUnlockSceneView> tattooUnlockScene, IRegisterDisposable disposable) { }

	private void ExitAnimationScene() { }

	private bool IsOpenBlackScreenActual() { }

	[AsyncStateMachine(typeof(<LoadSubsegmentMask>d__18))]
	private Task LoadSubsegmentMask() { }

	private void OpenAnimationScene() { }

	[AsyncStateMachine(typeof(<OpenBlackScreen>d__17))]
	private void OpenBlackScreen() { }

	[AsyncStateMachine(typeof(<StartAnimation>d__15))]
	private void StartAnimation() { }

	private bool TryExitOnUnlockFailed() { }

	public override void Update() { }

}

