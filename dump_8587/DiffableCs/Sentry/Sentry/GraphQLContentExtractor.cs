namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal static class GraphQLContentExtractor
{
	[CompilerGenerated]
	private struct <ExtractContentAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpContent content; //Field offset: 0x20
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x28
		[Nullable(0)]
		private Stream <contentStream>5__2; //Field offset: 0x30
		private long <originalPosition>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Stream> <>u__2; //Field offset: 0x50
		[Nullable(0)]
		private StreamReader <reader>5__4; //Field offset: 0x60
		[Nullable(0)]
		private ConfiguredTaskAwaiter<String> <>u__3; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExtractRequestContentAsync>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<GraphQLRequestContent> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpRequestMessage request; //Field offset: 0x20
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ExtractResponseContentAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Nullable`1<JsonElement>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpResponseMessage response; //Field offset: 0x20
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<ExtractContentAsync>d__3))]
	[NullableContext(2)]
	private static Task<String> ExtractContentAsync(HttpContent content, SentryOptions options) { }

	[AsyncStateMachine(typeof(<ExtractRequestContentAsync>d__0))]
	internal static Task<GraphQLRequestContent> ExtractRequestContentAsync(HttpRequestMessage request, SentryOptions options) { }

	[AsyncStateMachine(typeof(<ExtractResponseContentAsync>d__1))]
	internal static Task<Nullable`1<JsonElement>> ExtractResponseContentAsync(HttpResponseMessage response, SentryOptions options) { }

	[NullableContext(2)]
	private static void TrySeek(Stream stream, long position) { }

}

