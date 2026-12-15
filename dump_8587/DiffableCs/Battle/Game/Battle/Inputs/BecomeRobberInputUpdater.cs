namespace Game.Battle.Inputs;

public class BecomeRobberInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BecomeRobberInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly InputHoldModel _becomeRobberInputModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private bool _isRequest; //Field offset: 0x28

	public BecomeRobberInputUpdater(IBattleEntitiesModel battleEntitiesModel, InputHoldModel becomeRobberInputModel, IRoomConnection roomConnection) { }

	[AsyncStateMachine(typeof(<SendMessage>d__6))]
	private void SendMessage() { }

	public override void Update() { }

}

