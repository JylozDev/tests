namespace Models.Utils.Serialization.AsyncSerializers;

public class KeyValuePairAsyncSerializer : IAsyncSerializer<KeyValuePair`2<TKey, TValue>>, ISerializer<KeyValuePair`2<TKey, TValue>>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, KeyValuePair`2<TKey, TValue>>> <>t__builder; //Field offset: 0x0
		public KeyValuePairAsyncSerializer<TKey, TValue> <>4__this; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		private TKey <itemKey>5__2; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ISerializer<TKey> _keySerializer; //Field offset: 0x0
	private readonly IAsyncSerializer<TValue> _valueAsyncSerializer; //Field offset: 0x0

	public KeyValuePairAsyncSerializer`2(ISerializer<TKey> keySerializer, IAsyncSerializer<TValue> valueAsyncSerializer) { }

	public override void Put(KeyValuePair<TKey, TValue> value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out KeyValuePair<TKey, TValue>& value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__5))]
	public override IAwaiter<IEither`2<Unit, KeyValuePair`2<TKey, TValue>>> TryGetAsync(IBinaryReadStream stream) { }

}

