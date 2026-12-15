namespace DevToDev.Core.Internal.Networks.Platform;

internal sealed class PlatformHttpRequest : IPlatformHttpRequest
{
	[CompilerGenerated]
	private struct <Send>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public PlatformHttpRequest <>4__this; //Field offset: 0x20
		private HttpRequest <httpRequestMessage>5__2; //Field offset: 0x28
		private StringBuilder <traceMessageBuilder>5__3; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Response> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string CONTENT_TYPE_HEADER_NAME = "Content-Type"; //Field offset: 0x0
	private readonly PlatformHttpRequestSendDelegate httpRequestSendDelegate; //Field offset: 0x10
	private readonly HttpMethod httpMethod; //Field offset: 0x18
	private Uri requestUri; //Field offset: 0x20
	private BaseRequestContent requestContent; //Field offset: 0x28

	public PlatformHttpRequest(PlatformHttpRequestSendDelegate httpRequestSendDelegate, RequestMethod method) { }

	[AsyncStateMachine(typeof(<Send>d__8))]
	public override Task<Response> Send() { }

	public override void SetContent(BaseRequestContent content) { }

	public override void SetUri(Uri uri) { }

}

