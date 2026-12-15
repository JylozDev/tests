namespace Models.Utils.Serialization.AsyncSerializers;

public class AsyncItemsArrayAsyncSerializer : IAsyncSerializer<T[]>, ISerializer<T[]>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public IBinaryReadStream stream; //Field offset: 0x0
		public Awaiter<IEither`2<Unit, T[]>> awaiter; //Field offset: 0x0

		public <>c__DisplayClass8_0() { }

		internal void <TryGetArray>b__0() { }

	}

	[CompilerGenerated]
	private struct <TryGetArrayItems>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Unit>> <>t__builder; //Field offset: 0x0
		public T[] array; //Field offset: 0x0
		public AsyncItemsArrayAsyncSerializer<T> <>4__this; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		private int <count>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryGetAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, T[]>> <>t__builder; //Field offset: 0x0
		public AsyncItemsArrayAsyncSerializer<T> <>4__this; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		private T[] <array>5__2; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<T> _itemSerializer; //Field offset: 0x0
	private readonly Action<Int32, Action> _enqueueAsyncAction; //Field offset: 0x0
	private readonly AsyncItemsArrayAsyncSerializerSettings _asyncSettings; //Field offset: 0x0

	public AsyncItemsArrayAsyncSerializer`1(IAsyncSerializer<T> itemSerializer) { }

	public AsyncItemsArrayAsyncSerializer`1(IAsyncSerializer<T> itemSerializer, Action<Int32, Action> enqueueAsyncAction, in AsyncItemsArrayAsyncSerializerSettings asyncSettings) { }

	public override void Put(T[] value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out T[] value) { }

	private IAwaiter<IEither`2<Unit, T[]>> TryGetArray(IBinaryReadStream stream) { }

	[AsyncStateMachine(typeof(<TryGetArrayItems>d__9))]
	private IAwaiter<IEither`2<Unit, Unit>> TryGetArrayItems(IBinaryReadStream stream, T[] array) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, T[]>> TryGetAsync(IBinaryReadStream stream) { }

}

