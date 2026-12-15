namespace Game.Battle.Buffs;

public class SirenSendMessageUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendMessage>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SirenSendMessageUpdater <>4__this; //Field offset: 0x28
		public int carEntityId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IRoomConnection _battleConnection; //Field offset: 0x20
	private bool _isInProcess; //Field offset: 0x28

	public SirenSendMessageUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection battleConnection) { }

	[AsyncStateMachine(typeof(<SendMessage>d__7))]
	private void SendMessage(int carEntityId) { }

	public override void Update() { }

	private void WatchSiren() { }

}

