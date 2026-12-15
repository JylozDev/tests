namespace System.Text.Json.Nodes;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonNode
{
	[CompilerGenerated]
	private struct <ParseAsync>d__103 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JsonNode> <>t__builder; //Field offset: 0x8
		public Stream utf8Json; //Field offset: 0x20
		public JsonDocumentOptions documentOptions; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public Nullable<JsonNodeOptions> nodeOptions; //Field offset: 0x38
		private ConfiguredTaskAwaiter<JsonDocument> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private JsonNode _parent; //Field offset: 0x10
	private Nullable<JsonNodeOptions> _options; //Field offset: 0x18

	[Nullable(2)]
	public override JsonNode Item
	{
		[NullableContext(2)]
		 get { } //Length: 189
		[NullableContext(2)]
		 set { } //Length: 358
	}

	[Nullable(2)]
	public override JsonNode Item
	{
		 get { } //Length: 319
		 set { } //Length: 339
	}

	public Nullable<JsonNodeOptions> Options
	{
		 get { } //Length: 75
	}

	[Nullable(2)]
	public internal JsonNode Parent
	{
		[NullableContext(2)]
		 get { } //Length: 5
		internal set { } //Length: 13
	}

	public JsonNode Root
	{
		 get { } //Length: 33
	}

	internal JsonNode(Nullable<JsonNodeOptions> options = null) { }

	public JsonArray AsArray() { }

	public JsonObject AsObject() { }

	internal void AssignParent(JsonNode parent) { }

	public JsonValue AsValue() { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal static JsonNode ConvertFromValue(T value, Nullable<JsonNodeOptions> options = null) { }

	public JsonNode DeepClone() { }

	internal abstract JsonNode DeepCloneCore() { }

	[NullableContext(2)]
	public static bool DeepEquals(JsonNode node1, JsonNode node2) { }

	internal abstract bool DeepEqualsCore(JsonNode node) { }

	[NullableContext(2)]
	public override JsonNode get_Item(int index) { }

	public override JsonNode get_Item(string propertyName) { }

	public Nullable<JsonNodeOptions> get_Options() { }

	[NullableContext(2)]
	public JsonNode get_Parent() { }

	public JsonNode get_Root() { }

	public int GetElementIndex() { }

	internal abstract void GetPath(List<String> path, JsonNode child) { }

	public string GetPath() { }

	public string GetPropertyName() { }

	public override T GetValue() { }

	public JsonValueKind GetValueKind() { }

	internal abstract JsonValueKind GetValueKindCore() { }

	public static byte op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Byte> op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Boolean> op_Explicit(JsonNode value) { }

	public static bool op_Explicit(JsonNode value) { }

	public static char op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Char> op_Explicit(JsonNode value) { }

	public static DateTime op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<DateTime> op_Explicit(JsonNode value) { }

	public static DateTimeOffset op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<DateTimeOffset> op_Explicit(JsonNode value) { }

	public static decimal op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Decimal> op_Explicit(JsonNode value) { }

	public static double op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Double> op_Explicit(JsonNode value) { }

	public static Guid op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Guid> op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static string op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Int16> op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static Nullable<UInt64> op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	public static ulong op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static Nullable<UInt32> op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	public static uint op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static Nullable<UInt16> op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	public static ushort op_Explicit(JsonNode value) { }

	public static short op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Single> op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static Nullable<SByte> op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	public static sbyte op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Int64> op_Explicit(JsonNode value) { }

	public static long op_Explicit(JsonNode value) { }

	[NullableContext(2)]
	public static Nullable<Int32> op_Explicit(JsonNode value) { }

	public static int op_Explicit(JsonNode value) { }

	public static float op_Explicit(JsonNode value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<UInt64> value) { }

	[CLSCompliant(False)]
	public static JsonNode op_Implicit(ulong value) { }

	public static JsonNode op_Implicit(float value) { }

	[CLSCompliant(False)]
	public static JsonNode op_Implicit(uint value) { }

	public static JsonNode op_Implicit(bool value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Boolean> value) { }

	public static JsonNode op_Implicit(byte value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Byte> value) { }

	public static JsonNode op_Implicit(char value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Char> value) { }

	public static JsonNode op_Implicit(DateTime value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<DateTime> value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<UInt32> value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<DateTimeOffset> value) { }

	public static JsonNode op_Implicit(decimal value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Decimal> value) { }

	public static JsonNode op_Implicit(double value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Double> value) { }

	public static JsonNode op_Implicit(DateTimeOffset value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Guid> value) { }

	public static JsonNode op_Implicit(Guid value) { }

	[CLSCompliant(False)]
	public static JsonNode op_Implicit(ushort value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(string value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Single> value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<SByte> value) { }

	[CLSCompliant(False)]
	public static JsonNode op_Implicit(sbyte value) { }

	[CLSCompliant(False)]
	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<UInt16> value) { }

	public static JsonNode op_Implicit(long value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Int32> value) { }

	public static JsonNode op_Implicit(int value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Int16> value) { }

	public static JsonNode op_Implicit(short value) { }

	[NullableContext(2)]
	public static JsonNode op_Implicit(Nullable<Int64> value) { }

	[NullableContext(2)]
	public static JsonNode Parse(ref Utf8JsonReader reader, Nullable<JsonNodeOptions> nodeOptions = null) { }

	public static JsonNode Parse(string json, Nullable<JsonNodeOptions> nodeOptions = null, JsonDocumentOptions documentOptions = null) { }

	[NullableContext(0)]
	public static JsonNode Parse(ReadOnlySpan<Byte> utf8Json, Nullable<JsonNodeOptions> nodeOptions = null, JsonDocumentOptions documentOptions = null) { }

	public static JsonNode Parse(Stream utf8Json, Nullable<JsonNodeOptions> nodeOptions = null, JsonDocumentOptions documentOptions = null) { }

	[AsyncStateMachine(typeof(<ParseAsync>d__103))]
	public static Task<JsonNode> ParseAsync(Stream utf8Json, Nullable<JsonNodeOptions> nodeOptions = null, JsonDocumentOptions documentOptions = null, CancellationToken cancellationToken = null) { }

	[RequiresDynamicCode("Creating JsonValue instances with non-primitive types requires generating code at runtime.")]
	[RequiresUnreferencedCode("Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed.")]
	public void ReplaceWith(T value) { }

	public override void set_Item(string propertyName, JsonNode value) { }

	[NullableContext(2)]
	public override void set_Item(int index, JsonNode value) { }

	internal void set_Parent(JsonNode value) { }

	public string ToJsonString(JsonSerializerOptions options = null) { }

	public virtual string ToString() { }

	public abstract void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

	internal PooledByteBufferWriter WriteToPooledBuffer(JsonSerializerOptions options = null, JsonWriterOptions writerOptions = null, int bufferSize = 16384) { }

}

