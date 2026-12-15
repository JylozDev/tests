namespace DevToDev.Core.Internal.Networks.Platform;

internal sealed class PlatformHttpClient : IPlatformHttpClient, IDisposable
{
	[CompilerGenerated]
	private struct <Send>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response> <>t__builder; //Field offset: 0x8
		public PlatformHttpClient <>4__this; //Field offset: 0x20
		public HttpRequest httpRequestMessage; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Response> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IHttpTransportClient httpTransportClient; //Field offset: 0x10
	private bool disposed; //Field offset: 0x18

	public PlatformHttpClient(IHttpTransportClient httpTransportClient) { }

	public override IPlatformHttpRequest CreateRequest(RequestMethod method) { }

	public override void Dispose() { }

	private void EnsureNotDisposed() { }

	[AsyncStateMachine(typeof(<Send>d__5))]
	private Task<Response> Send(HttpRequest httpRequestMessage) { }

}

