namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public abstract class SentryMessageHandler : DelegatingHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Boolean> <>9__13_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, BaggageHeader> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <AddBaggageHeader>b__13_0(string h) { }

		[NullableContext(0)]
		internal BaggageHeader <AddBaggageHeader>b__13_1(string s) { }

	}

	[CompilerGenerated]
	private struct <SendAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<HttpResponseMessage> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpRequestMessage request; //Field offset: 0x20
		[Nullable(0)]
		public SentryMessageHandler <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private string <method>5__2; //Field offset: 0x38
		[Nullable(0)]
		private string <url>5__3; //Field offset: 0x40
		[Nullable(0)]
		private ISpan <span>5__4; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IHub _hub; //Field offset: 0x20
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x28
	private readonly object _innerHandlerLock; //Field offset: 0x30

	protected SentryMessageHandler() { }

	protected SentryMessageHandler(HttpMessageHandler innerHandler) { }

	protected SentryMessageHandler(IHub hub) { }

	protected SentryMessageHandler(HttpMessageHandler innerHandler, IHub hub) { }

	[NullableContext(2)]
	internal SentryMessageHandler(IHub hub, SentryOptions options, HttpMessageHandler innerHandler = null) { }

	[CompilerGenerated]
	[DebuggerHidden]
	[NullableContext(0)]
	private Task<HttpResponseMessage> <>n__0(HttpRequestMessage request, CancellationToken cancellationToken) { }

	private void AddBaggageHeader(HttpRequestMessage request) { }

	private void AddSentryTraceHeader(HttpRequestMessage request, ISpan parentSpan) { }

	private void AddTraceparentHeader(HttpRequestMessage request, ISpan parentSpan) { }

	protected private abstract void HandleResponse(HttpResponseMessage response, ISpan span, string method, string url) { }

	protected private abstract ISpan ProcessRequest(HttpRequestMessage request, string method, string url) { }

	private void PropagateTraceHeaders(HttpRequestMessage request, string url, ISpan parentSpan) { }

	[AsyncStateMachine(typeof(<SendAsync>d__10))]
	protected virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

}

