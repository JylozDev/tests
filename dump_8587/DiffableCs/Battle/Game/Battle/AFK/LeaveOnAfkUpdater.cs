namespace Game.Battle.AFK;

public class LeaveOnAfkUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <InterruptExit>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LeaveOnAfkUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Leave>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LeaveOnAfkUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputAction _anyAction; //Field offset: 0x10
	private readonly float _afkTimeToLeaveBattle; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleModelBattleEntitiesModel; //Field offset: 0x20
	private readonly IRoomConnection _battle; //Field offset: 0x28
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x30
	private float _lastActionTime; //Field offset: 0x38
	private bool _leaveWasTriggered; //Field offset: 0x3C
	private bool _isLeaveRequested; //Field offset: 0x3D
	private bool _isInterruptExitRequested; //Field offset: 0x3E

	public LeaveOnAfkUpdater(InputAction anyAction, float afkTimeToLeaveBattle, IBattleEntitiesModel battleModelBattleEntitiesModel, IRoomConnection battle, NetworkStatusModel networkStatusModel) { }

	[AsyncStateMachine(typeof(<InterruptExit>d__11))]
	private void InterruptExit() { }

	[AsyncStateMachine(typeof(<Leave>d__12))]
	private void Leave() { }

	public override void Update() { }

}

