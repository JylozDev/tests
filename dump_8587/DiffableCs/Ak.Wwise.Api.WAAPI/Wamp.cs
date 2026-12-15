//Type is in global namespace

public class Wamp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IEnumerable`1<Byte>, IEnumerable`1<Byte>> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Byte> <ReceiveMessage>b__24_0(IEnumerable<Byte> t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public CancellationToken ct; //Field offset: 0x10
		public Wamp <>4__this; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal void <StartListen>b__0() { }

	}

	[CompilerGenerated]
	private struct <Call>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		public string options; //Field offset: 0x28
		public string uri; //Field offset: 0x30
		public string args; //Field offset: 0x38
		public int timeout; //Field offset: 0x40
		private int <requestId>5__2; //Field offset: 0x44
		private TaskAwaiter <>u__1; //Field offset: 0x48
		private TaskAwaiter<Response> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Close>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		public int timeout; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter<Response> <>u__2; //Field offset: 0x38
		private CancellationTokenSource <cts>5__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Connect>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string host; //Field offset: 0x20
		public Wamp <>4__this; //Field offset: 0x28
		public int timeout; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		private TaskAwaiter<Response> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Receive>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		public int timeout; //Field offset: 0x28
		private TaskAwaiter<Task> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReceiveExpect>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		public int timeout; //Field offset: 0x28
		public Messages message; //Field offset: 0x2C
		public int requestId; //Field offset: 0x30
		private TaskAwaiter<Response> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReceiveMessage>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		private List<IEnumerable`1<Byte>> <segments>5__2; //Field offset: 0x28
		private ArraySegment<Byte> <segment>5__3; //Field offset: 0x30
		private TaskAwaiter<WebSocketReceiveResult> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Send>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int timeout; //Field offset: 0x20
		public string msg; //Field offset: 0x28
		public Wamp <>4__this; //Field offset: 0x30
		private CancellationTokenSource <cts>5__2; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Subscribe>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<UInt32> <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		public string options; //Field offset: 0x28
		public string topic; //Field offset: 0x30
		public int timeout; //Field offset: 0x38
		public PublishHandler publishEvent; //Field offset: 0x40
		private int <requestId>5__2; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50
		private TaskAwaiter<Response> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unsubscribe>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Wamp <>4__this; //Field offset: 0x20
		public uint subscriptionId; //Field offset: 0x28
		public int timeout; //Field offset: 0x2C
		private int <requestId>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		private TaskAwaiter<Response> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal sealed class DisconnectedHandler : MulticastDelegate
	{

		public DisconnectedHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	internal class ErrorException : Exception
	{
		[CompilerGenerated]
		private string <Json>k__BackingField; //Field offset: 0x90
		[CompilerGenerated]
		private Messages <MessageId>k__BackingField; //Field offset: 0x98
		[CompilerGenerated]
		private int <RequestId>k__BackingField; //Field offset: 0x9C
		[CompilerGenerated]
		private string <Uri>k__BackingField; //Field offset: 0xA0

		internal string Json
		{
			[CompilerGenerated]
			internal get { } //Length: 8
			[CompilerGenerated]
			internal set { } //Length: 19
		}

		internal Messages MessageId
		{
			[CompilerGenerated]
			internal get { } //Length: 7
			[CompilerGenerated]
			internal set { } //Length: 7
		}

		internal int RequestId
		{
			[CompilerGenerated]
			internal get { } //Length: 7
			[CompilerGenerated]
			internal set { } //Length: 7
		}

		internal string Uri
		{
			[CompilerGenerated]
			internal get { } //Length: 8
			[CompilerGenerated]
			internal set { } //Length: 19
		}

		public ErrorException(string message) { }

		public static ErrorException FromResponse(string response) { }

		[CompilerGenerated]
		internal string get_Json() { }

		[CompilerGenerated]
		internal Messages get_MessageId() { }

		[CompilerGenerated]
		internal int get_RequestId() { }

		[CompilerGenerated]
		internal string get_Uri() { }

		[CompilerGenerated]
		internal void set_Json(string value) { }

		[CompilerGenerated]
		internal void set_MessageId(Messages value) { }

		[CompilerGenerated]
		internal void set_RequestId(int value) { }

		[CompilerGenerated]
		internal void set_Uri(string value) { }

	}

	public enum Messages : int
	{
		HELLO = 1,
		WELCOME = 2,
		GOODBYE = 6,
		ERROR = 8,
		SUBSCRIBE = 32,
		SUBSCRIBED = 33,
		UNSUBSCRIBE = 34,
		UNSUBSCRIBED = 35,
		EVENT = 36,
		CALL = 48,
		RESULT = 50,
	}

	internal sealed class PublishHandler : MulticastDelegate
	{

		public PublishHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string json, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(string json) { }

	}

	private class Response
	{
		[CompilerGenerated]
		private Messages <MessageId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private int <RequestId>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private int <ContextSpecificResultId>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private uint <SubscriptionId>k__BackingField; //Field offset: 0x1C
		[CompilerGenerated]
		private string <Json>k__BackingField; //Field offset: 0x20

		public int ContextSpecificResultId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string Json
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Messages MessageId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int RequestId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public uint SubscriptionId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Response() { }

		[CompilerGenerated]
		public int get_ContextSpecificResultId() { }

		[CompilerGenerated]
		public string get_Json() { }

		[CompilerGenerated]
		public Messages get_MessageId() { }

		[CompilerGenerated]
		public int get_RequestId() { }

		[CompilerGenerated]
		public uint get_SubscriptionId() { }

		[CompilerGenerated]
		public void set_ContextSpecificResultId(int value) { }

		[CompilerGenerated]
		public void set_Json(string value) { }

		[CompilerGenerated]
		public void set_MessageId(Messages value) { }

		[CompilerGenerated]
		public void set_RequestId(int value) { }

		[CompilerGenerated]
		public void set_SubscriptionId(uint value) { }

	}

	internal class TimeoutException : Exception
	{

		public TimeoutException(string message) { }

	}

	internal class WampNotConnectedException : Exception
	{

		public WampNotConnectedException(string message) { }

	}

	[CompilerGenerated]
	private DisconnectedHandler Disconnected; //Field offset: 0x10
	private ClientWebSocket ws; //Field offset: 0x18
	private int sessionId; //Field offset: 0x20
	private int currentRequestId; //Field offset: 0x24
	private CancellationTokenSource stopServerTokenSource; //Field offset: 0x28
	private TaskCompletionSource<Response> taskCompletion; //Field offset: 0x30
	private ConcurrentDictionary<UInt32, PublishHandler> subscriptions; //Field offset: 0x38
	public CancellationTokenSource _connectionTokenSource; //Field offset: 0x40

	public event DisconnectedHandler Disconnected
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public Wamp() { }

	[CompilerGenerated]
	public void add_Disconnected(DisconnectedHandler value) { }

	[AsyncStateMachine(typeof(<Call>d__36))]
	internal Task<String> Call(string uri, string args, string options, int timeout) { }

	public void CancelCurrentConnection() { }

	[AsyncStateMachine(typeof(<Close>d__32))]
	internal Task Close(int timeout) { }

	[AsyncStateMachine(typeof(<Connect>d__28))]
	internal Task Connect(string host, int timeout) { }

	internal bool IsConnected() { }

	private void OnDisconnect() { }

	private Response Parse(string msg) { }

	private static Response ParseEvent(string msg) { }

	private static Response ParseGoodbye(string msg) { }

	private static Response ParseResult(string msg) { }

	private static Response ParseSubscribed(string msg) { }

	private static Response ParseUnsubscribed(string msg) { }

	private static Response ParseWelcome(string msg) { }

	private void ProcessEvent(Response message) { }

	[AsyncStateMachine(typeof(<Receive>d__25))]
	private Task<Response> Receive(int timeout) { }

	[AsyncStateMachine(typeof(<ReceiveExpect>d__26))]
	private Task<Response> ReceiveExpect(Messages message, int requestId, int timeout) { }

	[AsyncStateMachine(typeof(<ReceiveMessage>d__24))]
	private Task<Response> ReceiveMessage() { }

	[CompilerGenerated]
	public void remove_Disconnected(DisconnectedHandler value) { }

	[AsyncStateMachine(typeof(<Send>d__16))]
	private Task Send(string msg, int timeout) { }

	internal WebSocketState SocketState() { }

	private void StartListen() { }

	[AsyncStateMachine(typeof(<Subscribe>d__37))]
	internal Task<UInt32> Subscribe(string topic, string options, PublishHandler publishEvent, int timeout) { }

	[AsyncStateMachine(typeof(<Unsubscribe>d__38))]
	internal Task Unsubscribe(uint subscriptionId, int timeout) { }

}

