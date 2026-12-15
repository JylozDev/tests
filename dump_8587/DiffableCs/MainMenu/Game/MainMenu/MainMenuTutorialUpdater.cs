namespace Game.MainMenu;

public class MainMenuTutorialUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SyncStep>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MainMenuTutorialUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _cooldown = 10; //Field offset: 0x0
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly IRoomConnection _regionUserConnection; //Field offset: 0x20
	private readonly IInitedModel _regionUserInitedModel; //Field offset: 0x28
	private bool _isRequesting; //Field offset: 0x30
	private bool _isInited; //Field offset: 0x31
	private float _cooldownEndTs; //Field offset: 0x34

	public MainMenuTutorialUpdater(GlobalModel globalModel, IRoomConnection regionUserConnection, IInitedModel regionUserInitedModel) { }

	[AsyncStateMachine(typeof(<SyncStep>d__10))]
	private void SyncStep() { }

	public override void Update() { }

}

