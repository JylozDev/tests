namespace Analytics;

public class HttpSink : ISink, IDisposable
{
	[CompilerGenerated]
	private struct <SendAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public HttpSink <>4__this; //Field offset: 0x28
		public Byte[] message; //Field offset: 0x30
		private int <startIndex>5__2; //Field offset: 0x38
		private String[] <errors>5__3; //Field offset: 0x40
		private int <i>5__4; //Field offset: 0x48
		private int <index>5__5; //Field offset: 0x4C
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TrySendAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public Byte[] message; //Field offset: 0x20
		public HttpSink <>4__this; //Field offset: 0x28
		public Uri url; //Field offset: 0x30
		private HttpRequestMessage <request>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly HttpClient _httpClient; //Field offset: 0x10
	private readonly Uri[] _urls; //Field offset: 0x18
	private readonly string _mediaType; //Field offset: 0x20
	private int _startIndex; //Field offset: 0x28

	public HttpSink(IReadOnlyList<String> urls, string credentials, string mediaType) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<SendAsync>d__6))]
	private void SendAsync(Byte[] message) { }

	[AsyncStateMachine(typeof(<TrySendAsync>d__7))]
	private Task<String> TrySendAsync(Uri url, Byte[] message) { }

	public override ValueTask Write(ReadOnlyMemory<Byte> message) { }

}

