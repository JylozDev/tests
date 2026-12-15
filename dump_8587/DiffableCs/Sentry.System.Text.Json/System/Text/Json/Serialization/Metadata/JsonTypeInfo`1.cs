namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonTypeInfo : JsonTypeInfo
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public Func<Object> untypedCreateObject; //Field offset: 0x0

		public <>c__DisplayClass29_0() { }

		internal T <SetCreateObject>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_1
	{
		public Func<T> typedDelegate; //Field offset: 0x0

		public <>c__DisplayClass29_1() { }

		internal object <SetCreateObject>b__1() { }

	}

	[CompilerGenerated]
	private struct <DeserializeAsObjectAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x0
		public JsonTypeInfo<T> <>4__this; //Field offset: 0x0
		public Stream utf8Json; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DeserializeAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public JsonTypeInfo<T> <>4__this; //Field offset: 0x0
		public Stream utf8Json; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		private ReadBufferState <bufferState>5__2; //Field offset: 0x0
		private ReadStack <readStack>5__3; //Field offset: 0x0
		private JsonReaderState <jsonReaderState>5__4; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter<ReadBufferState> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SerializeAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		private object <>7__wrap7; //Field offset: 0x0
		private int <>7__wrap6; //Field offset: 0x0
		private object <>7__wrap5; //Field offset: 0x0
		private Utf8JsonWriter <writer>5__5; //Field offset: 0x0
		private WriteStack <state>5__4; //Field offset: 0x0
		private bool <isFinalBlock>5__3; //Field offset: 0x0
		private int <>7__wrap8; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0
		public object rootValueBoxed; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		public Stream utf8Json; //Field offset: 0x0
		public T rootValue; //Field offset: 0x0
		public JsonTypeInfo<T> <>4__this; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		private PooledByteBufferWriter <bufferWriter>5__2; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int MinSerializationsSampleSize = 10; //Field offset: 0x0
	internal JsonTypeInfo _asyncEnumerableQueueTypeInfo; //Field offset: 0x0
	private int _canUseSerializeHandlerInStreamingState; //Field offset: 0x0
	private int _serializationCount; //Field offset: 0x0
	private Action<Utf8JsonWriter, T> _serialize; //Field offset: 0x0
	private Func<T> _typedCreateObject; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonConverter<T> <EffectiveConverter>k__BackingField; //Field offset: 0x0

	private bool CanUseSerializeHandlerInStreaming
	{
		private get { } //Length: 29
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<T> CreateObject
	{
		 get { } //Length: 8
		 set { } //Length: 38
	}

	[Nullable(1)]
	internal JsonConverter<T> EffectiveConverter
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public internal Action<Utf8JsonWriter, T> SerializeHandler
	{
		 get { } //Length: 8
		internal set { } //Length: 58
	}

	internal JsonTypeInfo`1(JsonConverter converter, JsonSerializerOptions options) { }

	internal T ContinueDeserialize(ref ReadBufferState bufferState, ref JsonReaderState jsonReaderState, ref ReadStack readStack) { }

	virtual JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options) { }

	virtual JsonPropertyInfo CreatePropertyInfoForTypeInfo() { }

	internal T Deserialize(ref Utf8JsonReader reader, ref ReadStack state) { }

	internal T Deserialize(Stream utf8Json) { }

	internal virtual object DeserializeAsObject(Stream utf8Json) { }

	internal virtual object DeserializeAsObject(ref Utf8JsonReader reader, ref ReadStack state) { }

	[AsyncStateMachine(typeof(<DeserializeAsObjectAsync>d__5))]
	internal virtual ValueTask<Object> DeserializeAsObjectAsync(Stream utf8Json, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DeserializeAsync>d__1))]
	internal ValueTask<T> DeserializeAsync(Stream utf8Json, CancellationToken cancellationToken) { }

	private bool get_CanUseSerializeHandlerInStreaming() { }

	public Func<T> get_CreateObject() { }

	[CompilerGenerated]
	internal JsonConverter<T> get_EffectiveConverter() { }

	public Action<Utf8JsonWriter, T> get_SerializeHandler() { }

	private void OnRootLevelAsyncSerializationCompleted(long serializationSize) { }

	internal void Serialize(Stream utf8Json, in T rootValue, object rootValueBoxed = null) { }

	internal void Serialize(Utf8JsonWriter writer, in T rootValue, object rootValueBoxed = null) { }

	internal virtual void SerializeAsObject(Utf8JsonWriter writer, object rootValue) { }

	internal virtual void SerializeAsObject(Stream utf8Json, object rootValue) { }

	internal virtual Task SerializeAsObjectAsync(Stream utf8Json, object rootValue, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__9))]
	internal Task SerializeAsync(Stream utf8Json, T rootValue, CancellationToken cancellationToken, object rootValueBoxed = null) { }

	public void set_CreateObject(Func<T> value) { }

	internal void set_SerializeHandler(Action<Utf8JsonWriter, T> value) { }

	virtual void SetCreateObject(Delegate createObject) { }

}

