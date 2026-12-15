namespace Game.Battle.EntityModel.Player.Debug;

public class DebugShotsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public DebugShotsUpdater <>4__this; //Field offset: 0x10
		public GizmosContainer gizmosContainer; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private struct <SendEnable>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public DebugShotsUpdater <>4__this; //Field offset: 0x28
		public bool isEnabled; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IIncomingDebugShotsModel _incomingDebugShots; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private readonly DebugShotsData _debugShotsData; //Field offset: 0x28
	private readonly DebugShotsView _view; //Field offset: 0x30
	private bool _previousIsEnabled; //Field offset: 0x38

	public DebugShotsUpdater(BattleScreenView battleScreenView, IBattleEntitiesModel battleEntitiesModel, IIncomingDebugShotsModel incomingDebugShots, IRegisterDisposable registerDisposable, IRoomConnection roomConnection) { }

	private void AddNewClientShot(BattleCharacterModel model) { }

	private void DisableAllComponentsExceptTransform(GameObject gameObject) { }

	private GameObject[] GetGameObjects() { }

	private void OnDrawGizmos() { }

	private void ReceiveServerDebugShots() { }

	private void RecursiveClean(GameObject gameObject) { }

	[AsyncStateMachine(typeof(<SendEnable>d__13))]
	private void SendEnable(bool isEnabled) { }

	public override void Update() { }

}

