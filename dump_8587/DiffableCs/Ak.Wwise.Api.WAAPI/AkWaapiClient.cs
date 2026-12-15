//Type is in global namespace

internal class AkWaapiClient
{
	[CompilerGenerated]
	private struct <Call>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public AkWaapiClient <>4__this; //Field offset: 0x20
		public string args; //Field offset: 0x28
		public string options; //Field offset: 0x30
		public string uri; //Field offset: 0x38
		public int timeout; //Field offset: 0x40
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Close>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public AkWaapiClient <>4__this; //Field offset: 0x20
		public int timeout; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Connect>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public AkWaapiClient <>4__this; //Field offset: 0x20
		public string uri; //Field offset: 0x28
		public int timeout; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Subscribe>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<UInt32> <>t__builder; //Field offset: 0x8
		public AkWaapiClient <>4__this; //Field offset: 0x20
		public string options; //Field offset: 0x28
		public string topic; //Field offset: 0x30
		public PublishHandler publishHandler; //Field offset: 0x38
		public int timeout; //Field offset: 0x40
		private TaskAwaiter<UInt32> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unsubscribe>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public AkWaapiClient <>4__this; //Field offset: 0x20
		public uint subscriptionId; //Field offset: 0x28
		public int timeout; //Field offset: 0x2C
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public Wamp wamp; //Field offset: 0x10
	[CompilerGenerated]
	private DisconnectedHandler Disconnected; //Field offset: 0x18

	public event DisconnectedHandler Disconnected
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public AkWaapiClient() { }

	[CompilerGenerated]
	public void add_Disconnected(DisconnectedHandler value) { }

	[AsyncStateMachine(typeof(<Call>d__9))]
	public Task<String> Call(string uri, string args = "{}", string options = "{}", int timeout = 2147483647) { }

	public void CancelConnectionAttempt() { }

	[AsyncStateMachine(typeof(<Close>d__7))]
	public Task Close(int timeout = 2147483647) { }

	[AsyncStateMachine(typeof(<Connect>d__4))]
	public Task Connect(string uri = "ws://localhost:8080/waapi", int timeout = 2147483647) { }

	public bool IsConnected() { }

	[CompilerGenerated]
	public void remove_Disconnected(DisconnectedHandler value) { }

	[AsyncStateMachine(typeof(<Subscribe>d__10))]
	public Task<UInt32> Subscribe(string topic, string options, PublishHandler publishHandler, int timeout = 2147483647) { }

	[AsyncStateMachine(typeof(<Unsubscribe>d__11))]
	public Task Unsubscribe(uint subscriptionId, int timeout = 2147483647) { }

	private void Wamp_Disconnected() { }

}

