namespace Game.Network;

public class NetworkStateSendMessageUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <ResolveResponse>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IMessage message; //Field offset: 0x20
		public IEither<IValue, IValue> response; //Field offset: 0x28
		public NetworkStateSendMessageUpdater <>4__this; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkStateSendMessageUpdater <>4__this; //Field offset: 0x28
		public IRoomConnection roomConnection; //Field offset: 0x30
		public IMessage message; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40
		private TaskAwaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _delay = 1000; //Field offset: 0x0
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x10
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _inProgress; //Field offset: 0x28
	private long _lastMessageTs; //Field offset: 0x30

	public NetworkStateSendMessageUpdater(NetworkStatusModel networkStatusModel, INow now, IDelayedResponsesModel regionUserDelayedResponsesModel) { }

	private static void Log(IMessage message, IEither<IValue, IValue> response) { }

	[AsyncStateMachine(typeof(<ResolveResponse>d__9))]
	private Task ResolveResponse(IMessage message, IEither<IValue, IValue> response) { }

	[AsyncStateMachine(typeof(<SendMessage>d__8))]
	private void SendMessage(IRoomConnection roomConnection, IMessage message) { }

	public override void Update() { }

}

