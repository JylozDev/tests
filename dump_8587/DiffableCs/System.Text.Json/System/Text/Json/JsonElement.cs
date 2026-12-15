namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DefaultMember("Item")]
[IsReadOnly]
public struct JsonElement
{
	[DebuggerDisplay("{Current,nq}")]
	internal struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target; //Field offset: 0x0
		private int _curIdx; //Field offset: 0x10
		private readonly int _endIdxOrVersion; //Field offset: 0x14

		public override JsonElement Current
		{
			 get { } //Length: 91
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 126
		}

		internal ArrayEnumerator(JsonElement target, int currentIndex = -1) { }

		public override void Dispose() { }

		public override JsonElement get_Current() { }

		public ArrayEnumerator GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator<JsonElement> System.Collections.Generic.IEnumerable<System.Text.Json.JsonElement>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[DebuggerDisplay("{Current,nq}")]
	internal struct ObjectEnumerator : IEnumerable<JsonProperty>, IEnumerable, IEnumerator<JsonProperty>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target; //Field offset: 0x0
		private int _curIdx; //Field offset: 0x10
		private readonly int _endIdxOrVersion; //Field offset: 0x14

		public override JsonProperty Current
		{
			 get { } //Length: 114
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 149
		}

		internal ObjectEnumerator(JsonElement target, int currentIndex = -1) { }

		public override void Dispose() { }

		public override JsonProperty get_Current() { }

		public ObjectEnumerator GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator<JsonProperty> System.Collections.Generic.IEnumerable<System.Text.Json.JsonProperty>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private readonly JsonDocument _parent; //Field offset: 0x0
	private readonly int _idx; //Field offset: 0x8

	internal int MetadataDbIndex
	{
		internal get { } //Length: 4
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private JsonTokenType TokenType
	{
		private get { } //Length: 23
	}

	public JsonValueKind ValueKind
	{
		 get { } //Length: 144
	}

	internal JsonElement(JsonDocument parent, int idx) { }

	[CompilerGenerated]
	internal static bool <GetBoolean>g__ThrowJsonElementWrongTypeException|18_0(JsonTokenType actualType) { }

	private void CheckValidInstance() { }

	public ArrayEnumerator EnumerateArray() { }

	public ObjectEnumerator EnumerateObject() { }

	internal int get_MetadataDbIndex() { }

	private JsonTokenType get_TokenType() { }

	public JsonValueKind get_ValueKind() { }

	public int GetArrayLength() { }

	public bool GetBoolean() { }

	public int GetPropertyCount() { }

	internal string GetPropertyName() { }

	internal string GetPropertyRawText() { }

	internal ReadOnlyMemory<Byte> GetRawValue() { }

	[NullableContext(2)]
	public string GetString() { }

	public static JsonElement Parse(ReadOnlySpan<Byte> utf8Json, JsonDocumentOptions options = null) { }

	public static JsonElement ParseValue(ref Utf8JsonReader reader) { }

	internal static JsonElement ParseValue(ref Utf8JsonReader reader, bool allowDuplicateProperties) { }

	internal bool TextEqualsHelper(ReadOnlySpan<Byte> utf8Text, bool isPropertyName, bool shouldUnescape) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	public bool TryGetByte(out byte value) { }

	public bool TryGetDateTime(out DateTime value) { }

	public bool TryGetDateTimeOffset(out DateTimeOffset value) { }

	public bool TryGetDecimal(out decimal value) { }

	public bool TryGetDouble(out double value) { }

	public bool TryGetGuid(out Guid value) { }

	public bool TryGetInt16(out short value) { }

	public bool TryGetInt32(out int value) { }

	public bool TryGetInt64(out long value) { }

	public bool TryGetProperty(ReadOnlySpan<Char> propertyName, out JsonElement value) { }

	[NullableContext(1)]
	public bool TryGetProperty(string propertyName, out JsonElement value) { }

	[CLSCompliant(False)]
	public bool TryGetSByte(out sbyte value) { }

	public bool TryGetSingle(out float value) { }

	[CLSCompliant(False)]
	public bool TryGetUInt16(out ushort value) { }

	[CLSCompliant(False)]
	public bool TryGetUInt32(out uint value) { }

	[CLSCompliant(False)]
	public bool TryGetUInt64(out ulong value) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}

