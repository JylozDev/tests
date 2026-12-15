namespace Game.Battle.Player;

public class BollardInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BollardInputUpdater <>4__this; //Field offset: 0x28
		public int bollardId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly InputModel _bollardInputModel; //Field offset: 0x10
	private readonly BollardActiveModel _bollardActiveModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CopsRoleData _copsRoleData; //Field offset: 0x28
	private readonly IRoomConnection _roomConnection; //Field offset: 0x30
	private readonly ISetNow _now; //Field offset: 0x38
	private bool _isInProgress; //Field offset: 0x40

	public BollardInputUpdater(InputModel bollardInputModel, BollardActiveModel bollardActiveModel, IRoomConnection roomConnection, ISetNow now) { }

	[AsyncStateMachine(typeof(<SendMessage>d__9))]
	private void SendMessage(int bollardId) { }

	public override void Update() { }

}

