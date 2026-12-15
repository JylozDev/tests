namespace System.Text.Json;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class JsonSerializer
{
	[CompilerGenerated]
	private sealed class <<DeserializeAsyncEnumerableCore>g__CreateAsyncEnumerable|90_0>d : IAsyncEnumerable<T>, IAsyncEnumerator<T>, IAsyncDisposable, IValueTaskSource<Boolean>, IValueTaskSource, IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		private JsonReaderState <jsonReaderState>5__4; //Field offset: 0x0
		private ReadStack <readStack>5__3; //Field offset: 0x0
		private ReadBufferState <bufferState>5__2; //Field offset: 0x0
		public CancellationToken <>3__cancellationToken; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x0
		public Stream <>3__utf8Json; //Field offset: 0x0
		private Stream utf8Json; //Field offset: 0x0
		public JsonTypeInfo<Queue`1<T>> <>3__queueTypeInfo; //Field offset: 0x0
		private JsonTypeInfo<Queue`1<T>> queueTypeInfo; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private CancellationTokenSource <>x__combinedTokens; //Field offset: 0x0
		private bool <>w__disposeMode; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public ManualResetValueTaskSourceCore<Boolean> <>v__promiseOfValueOrEnd; //Field offset: 0x0
		public AsyncIteratorMethodBuilder <>t__builder; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter<ReadBufferState> <>u__1; //Field offset: 0x0
		private Queue<T> <queue>5__5; //Field offset: 0x0

		private override T System.Collections.Generic.IAsyncEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 172
		}

		[DebuggerHidden]
		public <<DeserializeAsyncEnumerableCore>g__CreateAsyncEnumerable|90_0>d`1(int <>1__state) { }

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		[DebuggerHidden]
		private override IAsyncEnumerator<T> System.Collections.Generic.IAsyncEnumerable<T>.GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IAsyncEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override ValueTask<Boolean> System.Collections.Generic.IAsyncEnumerator<T>.MoveNextAsync() { }

		[DebuggerHidden]
		private override ValueTask System.IAsyncDisposable.DisposeAsync() { }

		[DebuggerHidden]
		private override void System.Threading.Tasks.Sources.IValueTaskSource.GetResult(short token) { }

		[DebuggerHidden]
		private override ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource.GetStatus(short token) { }

		[DebuggerHidden]
		private override void System.Threading.Tasks.Sources.IValueTaskSource.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

		[DebuggerHidden]
		private override bool System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.GetResult(short token) { }

		[DebuggerHidden]
		private override ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.GetStatus(short token) { }

		[DebuggerHidden]
		private override void System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

	}

	[CompilerGenerated]
	private sealed class <>c__90
	{
		public static readonly <>c__90<T> <>9; //Field offset: 0x0
		public static Func<Queue`1<T>> <>9__90_2; //Field offset: 0x0

		private static <>c__90`1() { }

		public <>c__90`1() { }

		internal Queue<T> <DeserializeAsyncEnumerableCore>b__90_2() { }

	}

	internal const string SerializationUnreferencedCodeMessage = "JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved."; //Field offset: 0x0
	internal const string SerializationRequiresDynamicCodeMessage = "JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications."; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly bool <IsReflectionEnabledByDefault>k__BackingField; //Field offset: 0x0
	internal const string IdPropertyName = "$id"; //Field offset: 0x0
	internal const string RefPropertyName = "$ref"; //Field offset: 0x0
	internal const string TypePropertyName = "$type"; //Field offset: 0x0
	internal const string ValuesPropertyName = "$values"; //Field offset: 0x0
	internal const float FlushThreshold = 0,9; //Field offset: 0x0
	private static readonly Byte[] s_idPropertyName; //Field offset: 0x8
	private static readonly Byte[] s_refPropertyName; //Field offset: 0x10
	private static readonly Byte[] s_typePropertyName; //Field offset: 0x18
	private static readonly Byte[] s_valuesPropertyName; //Field offset: 0x20
	internal static readonly JsonEncodedText s_metadataId; //Field offset: 0x28
	internal static readonly JsonEncodedText s_metadataRef; //Field offset: 0x38
	internal static readonly JsonEncodedText s_metadataType; //Field offset: 0x48
	internal static readonly JsonEncodedText s_metadataValues; //Field offset: 0x58

	public static bool IsReflectionEnabledByDefault
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static JsonSerializer() { }

	[AsyncIteratorStateMachine(typeof(<<DeserializeAsyncEnumerableCore>g__CreateAsyncEnumerable|90_0>d`1))]
	[CompilerGenerated]
	internal static IAsyncEnumerable<T> <DeserializeAsyncEnumerableCore>g__CreateAsyncEnumerable|90_0(Stream utf8Json, JsonTypeInfo<Queue`1<T>> queueTypeInfo, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	internal static JsonTypeInfo<Queue`1<T>> <DeserializeAsyncEnumerableCore>g__CreateQueueTypeInfo|90_1(JsonTypeInfo<T> jsonTypeInfo) { }

	[CompilerGenerated]
	internal static string <TryHandleReferenceFromJsonNode>g__ReadAsStringMetadataValue|64_0(JsonNode jsonNode) { }

	[CompilerGenerated]
	internal static void <UnboxOnRead>g__ThrowUnableToCastValue|50_0(object value) { }

	internal static void CreateExtensionDataProperty(object obj, JsonPropertyInfo jsonPropertyInfo, JsonSerializerOptions options) { }

	[NullableContext(2)]
	public static TValue Deserialize(ref Utf8JsonReader reader, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(ReadOnlySpan<Byte> utf8Json, Type returnType, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	public static TValue Deserialize(ReadOnlySpan<Byte> utf8Json, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[NullableContext(0)]
	public static object Deserialize(ReadOnlySpan<Byte> utf8Json, JsonTypeInfo jsonTypeInfo) { }

	public static object Deserialize(ReadOnlySpan<Byte> utf8Json, Type returnType, JsonSerializerContext context) { }

	public static object Deserialize(ref Utf8JsonReader reader, Type returnType, JsonSerializerContext context) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(Stream utf8Json, Type returnType, JsonSerializerOptions options = null) { }

	public static TValue Deserialize(Stream utf8Json, JsonTypeInfo<TValue> jsonTypeInfo) { }

	public static object Deserialize(Stream utf8Json, JsonTypeInfo jsonTypeInfo) { }

	public static object Deserialize(Stream utf8Json, Type returnType, JsonSerializerContext context) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(string json, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(ReadOnlySpan<Char> json, JsonSerializerOptions options = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(string json, Type returnType, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(ReadOnlySpan<Char> json, Type returnType, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(ReadOnlySpan<Byte> utf8Json, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	public static TValue Deserialize(ReadOnlySpan<Char> json, JsonTypeInfo<TValue> jsonTypeInfo) { }

	public static object Deserialize(string json, JsonTypeInfo jsonTypeInfo) { }

	[NullableContext(0)]
	public static object Deserialize(ReadOnlySpan<Char> json, JsonTypeInfo jsonTypeInfo) { }

	public static object Deserialize(string json, Type returnType, JsonSerializerContext context) { }

	public static object Deserialize(ReadOnlySpan<Char> json, Type returnType, JsonSerializerContext context) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(ref Utf8JsonReader reader, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(ref Utf8JsonReader reader, Type returnType, JsonSerializerOptions options = null) { }

	public static object Deserialize(ref Utf8JsonReader reader, JsonTypeInfo jsonTypeInfo) { }

	public static TValue Deserialize(string json, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(Stream utf8Json, JsonSerializerOptions options = null) { }

	[Extension]
	public static object Deserialize(JsonNode node, Type returnType, JsonSerializerContext context) { }

	[Extension]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(JsonDocument document, Type returnType, JsonSerializerOptions options = null) { }

	[Extension]
	public static TValue Deserialize(JsonDocument document, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[Extension]
	public static object Deserialize(JsonDocument document, JsonTypeInfo jsonTypeInfo) { }

	[Extension]
	public static object Deserialize(JsonDocument document, Type returnType, JsonSerializerContext context) { }

	[Extension]
	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(JsonElement element, JsonSerializerOptions options = null) { }

	[Extension]
	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(JsonElement element, Type returnType, JsonSerializerOptions options = null) { }

	[Extension]
	[NullableContext(2)]
	public static TValue Deserialize(JsonElement element, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[Extension]
	public static object Deserialize(JsonElement element, JsonTypeInfo jsonTypeInfo) { }

	[Extension]
	public static object Deserialize(JsonElement element, Type returnType, JsonSerializerContext context) { }

	[Extension]
	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(JsonNode node, JsonSerializerOptions options = null) { }

	[Extension]
	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static object Deserialize(JsonNode node, Type returnType, JsonSerializerOptions options = null) { }

	[Extension]
	[NullableContext(2)]
	public static TValue Deserialize(JsonNode node, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[Extension]
	[NullableContext(2)]
	public static object Deserialize(JsonNode node, JsonTypeInfo jsonTypeInfo) { }

	[Extension]
	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static TValue Deserialize(JsonDocument document, JsonSerializerOptions options = null) { }

	public static ValueTask<Object> DeserializeAsync(Stream utf8Json, JsonTypeInfo jsonTypeInfo, CancellationToken cancellationToken = null) { }

	public static ValueTask<Object> DeserializeAsync(Stream utf8Json, Type returnType, JsonSerializerContext context, CancellationToken cancellationToken = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static ValueTask<Object> DeserializeAsync(Stream utf8Json, Type returnType, JsonSerializerOptions options = null, CancellationToken cancellationToken = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static ValueTask<TValue> DeserializeAsync(Stream utf8Json, JsonSerializerOptions options = null, CancellationToken cancellationToken = null) { }

	public static ValueTask<TValue> DeserializeAsync(Stream utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, CancellationToken cancellationToken = null) { }

	public static IAsyncEnumerable<TValue> DeserializeAsyncEnumerable(Stream utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, CancellationToken cancellationToken = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static IAsyncEnumerable<TValue> DeserializeAsyncEnumerable(Stream utf8Json, JsonSerializerOptions options = null, CancellationToken cancellationToken = null) { }

	private static IAsyncEnumerable<T> DeserializeAsyncEnumerableCore(Stream utf8Json, JsonTypeInfo<T> jsonTypeInfo, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public static bool get_IsReflectionEnabledByDefault() { }

	internal static MetadataPropertyName GetMetadataPropertyName(ReadOnlySpan<Byte> propertyName, PolymorphicTypeResolver resolver) { }

	internal static ReadOnlySpan<Byte> GetPropertyName(ref ReadStack state, ref Utf8JsonReader reader) { }

	private static Utf8JsonReader GetReaderScopedToNextValue(ref Utf8JsonReader reader, ref ReadStack state) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonTypeInfo GetTypeInfo(JsonSerializerOptions options, Type inputType) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonTypeInfo<T> GetTypeInfo(JsonSerializerOptions options) { }

	private static JsonTypeInfo GetTypeInfo(JsonSerializerContext context, Type inputType) { }

	internal static bool IsMetadataPropertyName(ReadOnlySpan<Byte> propertyName, PolymorphicTypeResolver resolver) { }

	internal static bool IsValidCreationHandlingValue(JsonObjectCreationHandling handling) { }

	internal static bool IsValidNumberHandlingValue(JsonNumberHandling handling) { }

	internal static bool IsValidUnmappedMemberHandlingValue(JsonUnmappedMemberHandling handling) { }

	internal static JsonPropertyInfo LookupProperty(object obj, ReadOnlySpan<Byte> unescapedPropertyName, ref ReadStack state, JsonSerializerOptions options, out bool useExtensionProperty, bool createExtensionProperty = true) { }

	private static TValue Read(ref Utf8JsonReader reader, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static object ReadAsObject(ref Utf8JsonReader reader, JsonTypeInfo jsonTypeInfo) { }

	private static TValue ReadFromNode(JsonNode node, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static object ReadFromNodeAsObject(JsonNode node, JsonTypeInfo jsonTypeInfo) { }

	private static TValue ReadFromSpan(ReadOnlySpan<Byte> utf8Json, JsonTypeInfo<TValue> jsonTypeInfo, Nullable<Int32> actualByteCount = null) { }

	private static TValue ReadFromSpan(ReadOnlySpan<Char> json, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static object ReadFromSpanAsObject(ReadOnlySpan<Char> json, JsonTypeInfo jsonTypeInfo) { }

	private static object ReadFromSpanAsObject(ReadOnlySpan<Byte> utf8Json, JsonTypeInfo jsonTypeInfo, Nullable<Int32> actualByteCount = null) { }

	internal static T ResolveReferenceId(ref ReadStack state) { }

	public static void Serialize(Utf8JsonWriter writer, TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	public static void Serialize(Utf8JsonWriter writer, object value, JsonTypeInfo jsonTypeInfo) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static string Serialize(TValue value, JsonSerializerOptions options = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static void Serialize(Utf8JsonWriter writer, object value, Type inputType, JsonSerializerOptions options = null) { }

	public static void Serialize(Stream utf8Json, object value, Type inputType, JsonSerializerContext context) { }

	public static string Serialize(TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	public static void Serialize(Stream utf8Json, object value, JsonTypeInfo jsonTypeInfo) { }

	public static void Serialize(Utf8JsonWriter writer, object value, Type inputType, JsonSerializerContext context) { }

	public static string Serialize(object value, JsonTypeInfo jsonTypeInfo) { }

	public static void Serialize(Stream utf8Json, TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static void Serialize(Stream utf8Json, object value, Type inputType, JsonSerializerOptions options = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static void Serialize(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static void Serialize(Stream utf8Json, TValue value, JsonSerializerOptions options = null) { }

	public static string Serialize(object value, Type inputType, JsonSerializerContext context) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static string Serialize(object value, Type inputType, JsonSerializerOptions options = null) { }

	public static Task SerializeAsync(Stream utf8Json, object value, Type inputType, JsonSerializerContext context, CancellationToken cancellationToken = null) { }

	public static Task SerializeAsync(Stream utf8Json, TValue value, JsonTypeInfo<TValue> jsonTypeInfo, CancellationToken cancellationToken = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static Task SerializeAsync(Stream utf8Json, object value, Type inputType, JsonSerializerOptions options = null, CancellationToken cancellationToken = null) { }

	public static Task SerializeAsync(Stream utf8Json, object value, JsonTypeInfo jsonTypeInfo, CancellationToken cancellationToken = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static Task SerializeAsync(Stream utf8Json, TValue value, JsonSerializerOptions options = null, CancellationToken cancellationToken = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonDocument SerializeToDocument(TValue value, JsonSerializerOptions options = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonDocument SerializeToDocument(object value, Type inputType, JsonSerializerOptions options = null) { }

	public static JsonDocument SerializeToDocument(TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	public static JsonDocument SerializeToDocument(object value, Type inputType, JsonSerializerContext context) { }

	public static JsonDocument SerializeToDocument(object value, JsonTypeInfo jsonTypeInfo) { }

	public static JsonElement SerializeToElement(object value, Type inputType, JsonSerializerContext context) { }

	public static JsonElement SerializeToElement(object value, JsonTypeInfo jsonTypeInfo) { }

	public static JsonElement SerializeToElement(TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonElement SerializeToElement(object value, Type inputType, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonElement SerializeToElement(TValue value, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	public static JsonNode SerializeToNode(object value, JsonTypeInfo jsonTypeInfo) { }

	public static JsonNode SerializeToNode(TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonNode SerializeToNode(object value, Type inputType, JsonSerializerOptions options = null) { }

	[NullableContext(2)]
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static JsonNode SerializeToNode(TValue value, JsonSerializerOptions options = null) { }

	public static JsonNode SerializeToNode(object value, Type inputType, JsonSerializerContext context) { }

	public static Byte[] SerializeToUtf8Bytes(object value, Type inputType, JsonSerializerContext context) { }

	public static Byte[] SerializeToUtf8Bytes(object value, JsonTypeInfo jsonTypeInfo) { }

	public static Byte[] SerializeToUtf8Bytes(TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static Byte[] SerializeToUtf8Bytes(object value, Type inputType, JsonSerializerOptions options = null) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static Byte[] SerializeToUtf8Bytes(TValue value, JsonSerializerOptions options = null) { }

	internal static bool TryGetReferenceForValue(object currentValue, ref WriteStack state, Utf8JsonWriter writer) { }

	internal static bool TryHandleReferenceFromJsonElement(ref Utf8JsonReader reader, ref ReadStack state, JsonElement element, out object referenceValue) { }

	internal static bool TryHandleReferenceFromJsonNode(ref Utf8JsonReader reader, ref ReadStack state, JsonNode jsonNode, out object referenceValue) { }

	internal static bool TryReadMetadata(JsonConverter converter, JsonTypeInfo jsonTypeInfo, ref Utf8JsonReader reader, ref ReadStack state) { }

	internal static T UnboxOnRead(object value) { }

	internal static T UnboxOnWrite(object value) { }

	private static void ValidateInputType(object value, Type inputType) { }

	internal static void ValidateMetadataForArrayConverter(JsonConverter converter, ref Utf8JsonReader reader, ref ReadStack state) { }

	internal static void ValidateMetadataForObjectConverter(ref ReadStack state) { }

	private static Byte[] WriteBytes(in TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static Byte[] WriteBytesAsObject(object value, JsonTypeInfo jsonTypeInfo) { }

	private static JsonDocument WriteDocument(in TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static JsonDocument WriteDocumentAsObject(object value, JsonTypeInfo jsonTypeInfo) { }

	private static JsonElement WriteElement(in TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static JsonElement WriteElementAsObject(object value, JsonTypeInfo jsonTypeInfo) { }

	internal static MetadataPropertyName WriteMetadataForCollection(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer) { }

	internal static MetadataPropertyName WriteMetadataForObject(JsonConverter jsonConverter, ref WriteStack state, Utf8JsonWriter writer) { }

	private static JsonNode WriteNode(in TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static JsonNode WriteNodeAsObject(object value, JsonTypeInfo jsonTypeInfo) { }

	private static string WriteString(in TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	private static string WriteStringAsObject(object value, JsonTypeInfo jsonTypeInfo) { }

}

