namespace Models.Utils.Serialization.AsyncSerializers;

public class ArrayAsyncSerializer : IAsyncSerializer<T[]>, ISerializer<T[]>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public int startIndex; //Field offset: 0x0
		public ArrayAsyncSerializer<T> <>4__this; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		public T[] array; //Field offset: 0x0
		public Awaiter<IEither`2<Unit, Unit>> awaiter; //Field offset: 0x0
		public int endIndex; //Field offset: 0x0

		public <>c__DisplayClass10_0() { }

		internal void <TryGetArrayItemsChunk>b__0() { }

	}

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
		public ArrayAsyncSerializer<T> <>4__this; //Field offset: 0x0
		public T[] array; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		private int <chunkSize>5__2; //Field offset: 0x0
		private int <chunkWeight>5__3; //Field offset: 0x0
		private int <count>5__4; //Field offset: 0x0
		private int <chunksCount>5__5; //Field offset: 0x0
		private int <chunkIndex>5__6; //Field offset: 0x0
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
		public ArrayAsyncSerializer<T> <>4__this; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		private T[] <array>5__2; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ISerializer<T> _itemSerializer; //Field offset: 0x0
	private readonly Action<Int32, Action> _enqueueAsyncAction; //Field offset: 0x0
	private readonly ArrayAsyncSerializerSettings _asyncSettings; //Field offset: 0x0

	public ArrayAsyncSerializer`1(ISerializer<T> itemSerializer) { }

	public ArrayAsyncSerializer`1(ISerializer<T> itemSerializer, Action<Int32, Action> enqueueAsyncAction, in ArrayAsyncSerializerSettings asyncSettings) { }

	public override void Put(T[] value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out T[] value) { }

	private IAwaiter<IEither`2<Unit, T[]>> TryGetArray(IBinaryReadStream stream) { }

	[AsyncStateMachine(typeof(<TryGetArrayItems>d__9))]
	private IAwaiter<IEither`2<Unit, Unit>> TryGetArrayItems(IBinaryReadStream stream, T[] array) { }

	private IAwaiter<IEither`2<Unit, Unit>> TryGetArrayItemsChunk(IBinaryReadStream stream, T[] array, int startIndex, int endIndex, int weight) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, T[]>> TryGetAsync(IBinaryReadStream stream) { }

}

