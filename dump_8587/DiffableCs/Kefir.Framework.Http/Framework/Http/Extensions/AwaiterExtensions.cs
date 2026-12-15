namespace Framework.Http.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class AwaiterExtensions
{
	[CompilerGenerated]
	private struct <Await>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 0})]
		public AsyncBuilder<IEither`2<ProtocolError`1<TError>, TResponse>> <>t__builder; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public IAwaiter<IEither`2<String, HttpResponse>> awaiter; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public JsonTypeInfo<TError> errorTypeInfo; //Field offset: 0x0
		public int errorStatusCode; //Field offset: 0x0
		[Nullable(0)]
		public JsonTypeInfo<TResponse> responseTypeInfo; //Field offset: 0x0
		[Nullable(0)]
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AwaitUnit>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncBuilder<IEither`2<ProtocolError`1<TError>, Unit>> <>t__builder; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public IAwaiter<IEither`2<String, HttpResponse>> awaiter; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public JsonTypeInfo<TError> errorTypeInfo; //Field offset: 0x0
		public int errorStatusCode; //Field offset: 0x0
		[Nullable(0)]
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<Await>d__0`2))]
	[Extension]
	public static IAwaiter<IEither`2<ProtocolError`1<TError>, TResponse>> Await(IAwaiter<IEither`2<String, HttpResponse>> awaiter, JsonTypeInfo<TResponse> responseTypeInfo, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) { }

	[AsyncStateMachine(typeof(<AwaitUnit>d__1`1))]
	[Extension]
	public static IAwaiter<IEither`2<ProtocolError`1<TError>, Unit>> AwaitUnit(IAwaiter<IEither`2<String, HttpResponse>> awaiter, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) { }

	private static string GetString(Byte[] data) { }

	private static ProtocolError<TError> MapError(int statusCode, Byte[] data, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) { }

	private static bool TryDeserialize(Byte[] data, JsonTypeInfo<T> jsonTypeInfo, out T result) { }

}

