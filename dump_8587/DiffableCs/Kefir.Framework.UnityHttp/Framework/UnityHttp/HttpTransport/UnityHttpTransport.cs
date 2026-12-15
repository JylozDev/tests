namespace Framework.UnityHttp.HttpTransport;

[Nullable(0)]
[NullableContext(1)]
public class UnityHttpTransport : IHttpTransport
{
	[CompilerGenerated]
	private struct <SendAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncBuilder<IEither`2<String, HttpResponse>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public UnityWebRequest request; //Field offset: 0x10
		[Nullable(0)]
		private UnityWebRequest <>7__wrap1; //Field offset: 0x18
		[Nullable(0)]
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly TimeSpan _timeout; //Field offset: 0x10

	public UnityHttpTransport(TimeSpan timeout) { }

	private void AddHeaders(UnityWebRequest request, ValueTuple<String, String>[] headers) { }

	private UnityWebRequest BuildRequest(HttpMethod method, Uri uri) { }

	public override IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri) { }

	public override IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri, ValueTuple<String, String>[] headers) { }

	public override IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri, ValueTuple<String, String>[] headers, Byte[] content) { }

	[AsyncStateMachine(typeof(<SendAsync>d__8))]
	private IAwaiter<IEither`2<String, HttpResponse>> SendAsync(UnityWebRequest request) { }

	private void SetContent(UnityWebRequest request, Byte[] content) { }

}

