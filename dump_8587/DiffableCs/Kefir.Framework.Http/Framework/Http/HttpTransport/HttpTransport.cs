namespace Framework.Http.HttpTransport;

[Nullable(0)]
[NullableContext(1)]
public class HttpTransport : IHttpTransport
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public IDeferred<IEither`2<String, HttpResponse>> deferred; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		[Nullable(0)]
		public HttpResponse httpResponse; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass11_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass11_1() { }

		internal void <SendAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_2
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass11_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass11_2() { }

		internal void <SendAsync>b__1() { }

	}

	[CompilerGenerated]
	private struct <SendAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public IDeferred<IEither`2<String, HttpResponse>> deferred; //Field offset: 0x28
		[Nullable(0)]
		public HttpTransport <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public HttpRequestMessage message; //Field offset: 0x38
		[Nullable(0)]
		private <>c__DisplayClass11_1 <>8__1; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass11_0 <>8__2; //Field offset: 0x48
		[Nullable(0)]
		private HttpResponseMessage <response>5__2; //Field offset: 0x50
		[Nullable(0)]
		private HttpContent <content>5__3; //Field offset: 0x58
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x60
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Byte[]> <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly HashSet<String> _contentHeaderNames; //Field offset: 0x10
	private readonly IActionQueue _queue; //Field offset: 0x18
	private readonly HttpClient _httpClient; //Field offset: 0x20

	public HttpTransport(IActionQueue queue, TimeSpan timeout) { }

	private void AddHeaders(HttpRequestMessage message, ValueTuple<String, String>[] headers) { }

	private HttpRequestMessage BuildRequest(HttpMethod method, Uri uri) { }

	private void Enqueue(Action command) { }

	public override IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri) { }

	public override IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri, ValueTuple<String, String>[] headers) { }

	public override IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri, ValueTuple<String, String>[] headers, Byte[] content) { }

	private IAwaiter<IEither`2<String, HttpResponse>> Send(HttpRequestMessage request) { }

	[AsyncStateMachine(typeof(<SendAsync>d__11))]
	private void SendAsync(HttpRequestMessage message, IDeferred<IEither`2<String, HttpResponse>> deferred) { }

	private void SetContent(HttpRequestMessage message, Byte[] content) { }

}

