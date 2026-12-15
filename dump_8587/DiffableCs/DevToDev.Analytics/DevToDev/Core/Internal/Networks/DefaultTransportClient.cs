namespace DevToDev.Core.Internal.Networks;

internal class DefaultTransportClient : IHttpTransportClient, IDisposable
{
	[CompilerGenerated]
	private struct <SendAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public HttpRequest request; //Field offset: 0x20
		public DefaultTransportClient <>4__this; //Field offset: 0x28
		private HttpRequestMessage <httpRequestMessage>5__2; //Field offset: 0x30
		private HttpResponseMessage <response>5__3; //Field offset: 0x38
		private string <contentAsString>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter<String> <>u__2; //Field offset: 0x58
		private ConfiguredTaskAwaiter<Byte[]> <>u__3; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string CONTENT_TYPE_HEADER_NAME = "Content-Type"; //Field offset: 0x0
	private readonly HttpClient httpClient; //Field offset: 0x10
	private bool disposed; //Field offset: 0x18

	public DefaultTransportClient() { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	[AsyncStateMachine(typeof(<SendAsync>d__3))]
	public override Task<Response> SendAsync(HttpRequest request) { }

}

