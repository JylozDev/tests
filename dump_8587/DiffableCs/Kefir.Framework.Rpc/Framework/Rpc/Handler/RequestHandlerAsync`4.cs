namespace Framework.Rpc.Handler;

[Nullable(0)]
[NullableContext(1)]
public class RequestHandlerAsync : IHandler<TArguments, IAwaiter`1<IMemoryOwner`1<Byte>>>
{
	[CompilerGenerated]
	private struct <Handle>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncBuilder<IMemoryOwner`1<Byte>> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public RequestHandlerAsync<TDestination, TArguments, TInput, TOutput> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public IBinaryReadStream inputStream; //Field offset: 0x0
		[Nullable(0)]
		public TArguments arguments; //Field offset: 0x0
		[Nullable(0)]
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RequestHeader<TDestination, TInput, TOutput> _header; //Field offset: 0x0
	private readonly Func<TArguments, TInput, IAwaiter`1<TOutput>> _handler; //Field offset: 0x0
	private readonly IPooledBinaryWriteStream _outputStream; //Field offset: 0x0

	public RequestHandlerAsync`4(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, IAwaiter`1<TOutput>> handler, IPooledBinaryWriteStream outputStream) { }

	[AsyncStateMachine(typeof(<Handle>d__4))]
	public override IAwaiter<IMemoryOwner`1<Byte>> Handle(IBinaryReadStream inputStream, TArguments arguments) { }

}

