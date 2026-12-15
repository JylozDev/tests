namespace System.Text.Json;

public sealed class JsonDocument : IDisposable
{
	[CompilerGenerated]
	private struct <>c__DisplayClass81_0
	{
		public JsonTokenType tokenType; //Field offset: 0x0

	}

	[IsReadOnly]
	public struct DbRow
	{
		private readonly int _location; //Field offset: 0x0
		private readonly int _sizeOrLengthUnion; //Field offset: 0x4
		private readonly int _numberOfRowsAndTypeUnion; //Field offset: 0x8

		internal bool HasComplexChildren
		{
			internal get { } //Length: 7
		}

		internal bool IsSimpleValue
		{
			internal get { } //Length: 17
		}

		internal bool IsUnknownSize
		{
			internal get { } //Length: 8
		}

		internal int Location
		{
			internal get { } //Length: 3
		}

		internal int NumberOfRows
		{
			internal get { } //Length: 9
		}

		internal int SizeOrLength
		{
			internal get { } //Length: 8
		}

		internal JsonTokenType TokenType
		{
			internal get { } //Length: 7
		}

		internal DbRow(JsonTokenType jsonTokenType, int location, int sizeOrLength) { }

		internal bool get_HasComplexChildren() { }

		internal bool get_IsSimpleValue() { }

		internal bool get_IsUnknownSize() { }

		internal int get_Location() { }

		internal int get_NumberOfRows() { }

		internal int get_SizeOrLength() { }

		internal JsonTokenType get_TokenType() { }

	}

	private struct MetadataDb : IDisposable
	{
		[CompilerGenerated]
		private int <Length>k__BackingField; //Field offset: 0x0
		private Byte[] _data; //Field offset: 0x8
		private bool _convertToAlloc; //Field offset: 0x10
		private bool _isLocked; //Field offset: 0x11

		internal int Length
		{
			[CompilerGenerated]
			[IsReadOnly]
			internal get { } //Length: 3
			[CompilerGenerated]
			private set { } //Length: 3
		}

		private MetadataDb(Byte[] initialDb, bool isLocked, bool convertToAlloc) { }

		internal void Append(JsonTokenType tokenType, int startLocation, int length) { }

		internal void CompleteAllocations() { }

		internal static MetadataDb CreateLocked(int payloadLength) { }

		internal static MetadataDb CreateRented(int payloadLength, bool convertToAlloc) { }

		public override void Dispose() { }

		private void Enlarge() { }

		internal int FindIndexOfFirstUnsetSizeOrLength(JsonTokenType lookupType) { }

		private int FindOpenElement(JsonTokenType lookupType) { }

		internal DbRow Get(int index) { }

		[CompilerGenerated]
		[IsReadOnly]
		internal int get_Length() { }

		internal JsonTokenType GetJsonTokenType(int index) { }

		[CompilerGenerated]
		private void set_Length(int value) { }

		internal void SetHasComplexChildren(int index) { }

		internal void SetLength(int index, int length) { }

		internal void SetNumberOfRows(int index, int numberOfRows) { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	private struct PropertyNameSet : IDisposable
	{
		private sealed class PropertyNameComparer : IEqualityComparer<ReadOnlyMemory`1<Byte>>
		{
			internal static readonly PropertyNameComparer Instance; //Field offset: 0x0

			private static PropertyNameComparer() { }

			public PropertyNameComparer() { }

			public override bool Equals(ReadOnlyMemory<Byte> left, ReadOnlyMemory<Byte> right) { }

			public override int GetHashCode(ReadOnlyMemory<Byte> name) { }

		}

		private HashSet<ReadOnlyMemory`1<Byte>> _hashSet; //Field offset: 0x0
		private int _arraySetCount; //Field offset: 0x8
		private bool _useArraySet; //Field offset: 0xC
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Start", "Length"})]
		private readonly ValueTuple<Int32, Int32>[] _arraySet; //Field offset: 0x10

		public PropertyNameSet() { }

		internal void AddPropertyName(JsonProperty property, JsonDocument document) { }

		[IsReadOnly]
		public override void Dispose() { }

		internal void Reset() { }

		internal void SetCapacity(int capacity) { }

		private void SwitchToHashSet(ReadOnlyMemory<Byte> utf8Json) { }

	}

	[IsReadOnly]
	private struct StackRow
	{
		internal readonly int SizeOrLength; //Field offset: 0x0
		internal readonly int NumberOfRows; //Field offset: 0x4

		internal StackRow(int sizeOrLength = 0, int numberOfRows = -1) { }

	}

	private struct StackRowStack : IDisposable
	{
		private Byte[] _rentedBuffer; //Field offset: 0x0
		private int _topOfStack; //Field offset: 0x8

		public StackRowStack(int initialSize) { }

		public override void Dispose() { }

		private void Enlarge() { }

		internal StackRow Pop() { }

		internal void Push(StackRow row) { }

	}

	private static JsonDocument s_nullLiteral; //Field offset: 0x0
	private static JsonDocument s_trueLiteral; //Field offset: 0x8
	private static JsonDocument s_falseLiteral; //Field offset: 0x10
	private ReadOnlyMemory<Byte> _utf8Json; //Field offset: 0x10
	private MetadataDb _parsedData; //Field offset: 0x20
	private Byte[] _extraRentedArrayPoolBytes; //Field offset: 0x38
	private PooledByteBufferWriter _extraPooledByteBufferWriter; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsDisposable>k__BackingField; //Field offset: 0x48

	internal bool IsDisposable
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public JsonElement RootElement
	{
		 get { } //Length: 35
	}

	private JsonDocument(ReadOnlyMemory<Byte> utf8Json, MetadataDb parsedData, Byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true) { }

	[CompilerGenerated]
	internal static JsonDocument <CreateForLiteral>g__Create|81_0(Byte[] utf8Json, ref <>c__DisplayClass81_0 unnamed_param_1) { }

	private static void CheckExpectedType(JsonTokenType expected, JsonTokenType actual) { }

	private void CheckNotDisposed() { }

	private static void CheckSupportedOptions(JsonReaderOptions readerOptions, string paramName) { }

	private static void ClearAndReturn(ArraySegment<Byte> rented) { }

	private static JsonDocument CreateForLiteral(JsonTokenType tokenType) { }

	public override void Dispose() { }

	[CompilerGenerated]
	internal bool get_IsDisposable() { }

	public JsonElement get_RootElement() { }

	internal int GetArrayLength(int index) { }

	internal int GetEndIndex(int index, bool includeEndElement) { }

	internal JsonTokenType GetJsonTokenType(int index) { }

	internal string GetNameOfPropertyValue(int index) { }

	internal int GetPropertyCount(int index) { }

	private ReadOnlyMemory<Byte> GetPropertyRawValue(int valueIndex) { }

	internal string GetPropertyRawValueAsString(int valueIndex) { }

	internal ReadOnlyMemory<Byte> GetRawValue(int index, bool includeQuotes) { }

	internal string GetRawValueAsString(int index) { }

	internal string GetString(int index, JsonTokenType expectedType) { }

	public static JsonDocument Parse(ReadOnlyMemory<Byte> utf8Json, JsonDocumentOptions options = null) { }

	private static void Parse(ReadOnlySpan<Byte> utf8JsonSpan, JsonReaderOptions readerOptions, ref MetadataDb database, ref StackRowStack stack) { }

	private static JsonDocument Parse(ReadOnlyMemory<Byte> utf8Json, JsonReaderOptions readerOptions, Byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool allowDuplicateProperties = true) { }

	private static JsonDocument ParseUnrented(ReadOnlyMemory<Byte> utf8Json, JsonReaderOptions readerOptions, JsonTokenType tokenType = 0, bool allowDuplicateProperties = true) { }

	internal static JsonDocument ParseValue(ref Utf8JsonReader reader, bool allowDuplicateProperties) { }

	internal static JsonDocument ParseValue(ReadOnlySpan<Byte> utf8Json, JsonDocumentOptions options) { }

	[NullableContext(1)]
	public static JsonDocument ParseValue(ref Utf8JsonReader reader) { }

	internal bool TextEquals(int index, ReadOnlySpan<Byte> otherUtf8Text, bool isPropertyName, bool shouldUnescape) { }

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<Char> propertyName, out JsonElement value) { }

	private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<Byte> propertyName, out JsonElement value) { }

	internal bool TryGetValue(int index, out DateTimeOffset value) { }

	internal bool TryGetValue(int index, out float value) { }

	internal bool TryGetValue(int index, out int value) { }

	internal bool TryGetValue(int index, out uint value) { }

	internal bool TryGetValue(int index, out long value) { }

	internal bool TryGetValue(int index, out ulong value) { }

	internal bool TryGetValue(int index, out Guid value) { }

	internal bool TryGetValue(int index, out double value) { }

	internal bool TryGetValue(int index, out ushort value) { }

	internal bool TryGetValue(int index, out short value) { }

	internal bool TryGetValue(int index, out decimal value) { }

	internal bool TryGetValue(int index, out byte value) { }

	internal bool TryGetValue(int index, out sbyte value) { }

	internal bool TryGetValue(int index, out DateTime value) { }

	internal static bool TryParseValue(ref Utf8JsonReader reader, out JsonDocument document, bool shouldThrow, bool useArrayPools, bool allowDuplicateProperties = true) { }

	private ReadOnlySpan<Byte> UnescapeString(in DbRow row, out ArraySegment<Byte>& rented) { }

	private static void ValidateDuplicatePropertiesCore(JsonDocument document) { }

	private static void ValidateNoDuplicateProperties(JsonDocument document) { }

	private void WriteComplexElement(int index, Utf8JsonWriter writer) { }

	internal void WriteElementTo(int index, Utf8JsonWriter writer) { }

	private void WritePropertyName(in DbRow row, Utf8JsonWriter writer) { }

	private void WriteString(in DbRow row, Utf8JsonWriter writer) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}

