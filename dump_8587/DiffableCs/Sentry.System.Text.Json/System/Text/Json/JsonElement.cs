namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DefaultMember("Item")]
[IsReadOnly]
internal struct JsonElement
{
	[DebuggerDisplay("{Current,nq}")]
	internal struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target; //Field offset: 0x0
		private int _curIdx; //Field offset: 0x10
		private readonly int _endIdxOrVersion; //Field offset: 0x14

		public override JsonElement Current
		{
			 get { } //Length: 72
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 105
		}

		internal ArrayEnumerator(JsonElement target) { }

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
			 get { } //Length: 153
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 177
		}

		internal ObjectEnumerator(JsonElement target) { }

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

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	private string DebuggerDisplay
	{
		private get { } //Length: 129
	}

	public JsonElement Item
	{
		 get { } //Length: 115
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private JsonTokenType TokenType
	{
		private get { } //Length: 109
	}

	public JsonValueKind ValueKind
	{
		 get { } //Length: 169
	}

	internal JsonElement(JsonDocument parent, int idx) { }

	[CompilerGenerated]
	internal static bool <GetBoolean>g__ThrowJsonElementWrongTypeException|17_0(JsonTokenType actualType) { }

	private void CheckValidInstance() { }

	public JsonElement Clone() { }

	public ArrayEnumerator EnumerateArray() { }

	public ObjectEnumerator EnumerateObject() { }

	private string get_DebuggerDisplay() { }

	public JsonElement get_Item(int index) { }

	private JsonTokenType get_TokenType() { }

	public JsonValueKind get_ValueKind() { }

	public int GetArrayLength() { }

	public bool GetBoolean() { }

	public byte GetByte() { }

	[NullableContext(1)]
	public Byte[] GetBytesFromBase64() { }

	public DateTime GetDateTime() { }

	public DateTimeOffset GetDateTimeOffset() { }

	public decimal GetDecimal() { }

	public double GetDouble() { }

	public Guid GetGuid() { }

	public short GetInt16() { }

	public int GetInt32() { }

	public long GetInt64() { }

	public JsonElement GetProperty(ReadOnlySpan<Byte> utf8PropertyName) { }

	public JsonElement GetProperty(ReadOnlySpan<Char> propertyName) { }

	[NullableContext(1)]
	public JsonElement GetProperty(string propertyName) { }

	internal string GetPropertyName() { }

	internal string GetPropertyRawText() { }

	[NullableContext(1)]
	public string GetRawText() { }

	internal ReadOnlyMemory<Byte> GetRawValue() { }

	[CLSCompliant(False)]
	public sbyte GetSByte() { }

	public float GetSingle() { }

	[NullableContext(2)]
	public string GetString() { }

	[CLSCompliant(False)]
	public ushort GetUInt16() { }

	[CLSCompliant(False)]
	public uint GetUInt32() { }

	[CLSCompliant(False)]
	public ulong GetUInt64() { }

	public static JsonElement ParseValue(ref Utf8JsonReader reader) { }

	internal static JsonElement ParseValue(Stream utf8Json, JsonDocumentOptions options) { }

	internal static JsonElement ParseValue(ReadOnlySpan<Byte> utf8Json, JsonDocumentOptions options) { }

	internal static JsonElement ParseValue(string json, JsonDocumentOptions options) { }

	internal bool TextEqualsHelper(ReadOnlySpan<Char> text, bool isPropertyName) { }

	internal bool TextEqualsHelper(ReadOnlySpan<Byte> utf8Text, bool isPropertyName, bool shouldUnescape) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	public bool TryGetByte(out byte value) { }

	[NullableContext(2)]
	public bool TryGetBytesFromBase64(out Byte[] value) { }

	public bool TryGetDateTime(out DateTime value) { }

	public bool TryGetDateTimeOffset(out DateTimeOffset value) { }

	public bool TryGetDecimal(out decimal value) { }

	public bool TryGetDouble(out double value) { }

	public bool TryGetGuid(out Guid value) { }

	public bool TryGetInt16(out short value) { }

	public bool TryGetInt32(out int value) { }

	public bool TryGetInt64(out long value) { }

	public bool TryGetProperty(ReadOnlySpan<Byte> utf8PropertyName, out JsonElement value) { }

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

	public static bool TryParseValue(ref Utf8JsonReader reader, out Nullable<JsonElement>& element) { }

	public bool ValueEquals(ReadOnlySpan<Char> text) { }

	[NullableContext(2)]
	public bool ValueEquals(string text) { }

	public bool ValueEquals(ReadOnlySpan<Byte> utf8Text) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}

