namespace System.Text.Json;

internal sealed class JsonDocument : IDisposable
{
	[CompilerGenerated]
	private struct <>c__DisplayClass73_0
	{
		public JsonTokenType tokenType; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <ParseAsyncCore>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JsonDocument> <>t__builder; //Field offset: 0x8
		public Stream utf8Json; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonDocumentOptions options; //Field offset: 0x30
		private ConfiguredTaskAwaiter<ArraySegment<Byte>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseAsyncCoreUnrented>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JsonDocument> <>t__builder; //Field offset: 0x8
		public Stream utf8Json; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonDocumentOptions options; //Field offset: 0x30
		private ConfiguredTaskAwaiter<ArraySegment<Byte>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadToEndAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ArraySegment`1<Byte>> <>t__builder; //Field offset: 0x8
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <written>5__2; //Field offset: 0x30
		private Byte[] <rented>5__3; //Field offset: 0x38
		private int <utf8BomLength>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[IsReadOnly]
	public struct DbRow
	{
		internal const int Size = 12; //Field offset: 0x0
		internal const int UnknownSize = -1; //Field offset: 0x0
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
		private const int SizeOrLengthOffset = 4; //Field offset: 0x0
		private const int NumberOfRowsOffset = 8; //Field offset: 0x0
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

		internal MetadataDb(Byte[] completeDb) { }

		internal void Append(JsonTokenType tokenType, int startLocation, int length) { }

		[Conditional("DEBUG")]
		private void AssertValidIndex(int index) { }

		internal void CompleteAllocations() { }

		internal MetadataDb CopySegment(int startIndex, int endIndex) { }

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

	[IsReadOnly]
	private struct StackRow
	{
		internal const int Size = 8; //Field offset: 0x0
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
	private const int UnseekableStreamInitialRentSize = 4096; //Field offset: 0x0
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
		 get { } //Length: 41
	}

	private JsonDocument(ReadOnlyMemory<Byte> utf8Json, MetadataDb parsedData, Byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true) { }

	[CompilerGenerated]
	internal static JsonDocument <CreateForLiteral>g__Create|73_0(Byte[] utf8Json, ref <>c__DisplayClass73_0 unnamed_param_1) { }

	private static void CheckExpectedType(JsonTokenType expected, JsonTokenType actual) { }

	private void CheckNotDisposed() { }

	private static void CheckSupportedOptions(JsonReaderOptions readerOptions, string paramName) { }

	private static void ClearAndReturn(ArraySegment<Byte> rented) { }

	internal JsonElement CloneElement(int index) { }

	private static JsonDocument CreateForLiteral(JsonTokenType tokenType) { }

	public override void Dispose() { }

	[CompilerGenerated]
	internal bool get_IsDisposable() { }

	public JsonElement get_RootElement() { }

	internal JsonElement GetArrayIndexElement(int currentIndex, int arrayIndex) { }

	internal int GetArrayLength(int index) { }

	internal int GetEndIndex(int index, bool includeEndElement) { }

	internal JsonTokenType GetJsonTokenType(int index) { }

	internal string GetNameOfPropertyValue(int index) { }

	private ReadOnlyMemory<Byte> GetPropertyRawValue(int valueIndex) { }

	internal string GetPropertyRawValueAsString(int valueIndex) { }

	internal ReadOnlyMemory<Byte> GetRawValue(int index, bool includeQuotes) { }

	internal string GetRawValueAsString(int index) { }

	internal ReadOnlyMemory<Byte> GetRootRawValue() { }

	internal string GetString(int index, JsonTokenType expectedType) { }

	public static JsonDocument Parse(ReadOnlySequence<Byte> utf8Json, JsonDocumentOptions options = null) { }

	private static JsonDocument Parse(ReadOnlyMemory<Byte> utf8Json, JsonReaderOptions readerOptions, Byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null) { }

	[NullableContext(1)]
	public static JsonDocument Parse(Stream utf8Json, JsonDocumentOptions options = null) { }

	[NullableContext(1)]
	public static JsonDocument Parse(string json, JsonDocumentOptions options = null) { }

	public static JsonDocument Parse(ReadOnlyMemory<Char> json, JsonDocumentOptions options = null) { }

	private static void Parse(ReadOnlySpan<Byte> utf8JsonSpan, JsonReaderOptions readerOptions, ref MetadataDb database, ref StackRowStack stack) { }

	public static JsonDocument Parse(ReadOnlyMemory<Byte> utf8Json, JsonDocumentOptions options = null) { }

	[NullableContext(1)]
	public static Task<JsonDocument> ParseAsync(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<ParseAsyncCore>d__65))]
	private static Task<JsonDocument> ParseAsyncCore(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<ParseAsyncCoreUnrented>d__66))]
	internal static Task<JsonDocument> ParseAsyncCoreUnrented(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	internal static JsonDocument ParseRented(PooledByteBufferWriter utf8Json, JsonDocumentOptions options = null) { }

	private static JsonDocument ParseUnrented(ReadOnlyMemory<Byte> utf8Json, JsonReaderOptions readerOptions, JsonTokenType tokenType = 0) { }

	internal static JsonDocument ParseValue(ReadOnlyMemory<Char> json, JsonDocumentOptions options) { }

	internal static JsonDocument ParseValue(ReadOnlySpan<Byte> utf8Json, JsonDocumentOptions options) { }

	internal static JsonDocument ParseValue(Stream utf8Json, JsonDocumentOptions options) { }

	[NullableContext(1)]
	public static JsonDocument ParseValue(ref Utf8JsonReader reader) { }

	internal static JsonDocument ParseValue(string json, JsonDocumentOptions options) { }

	private static ArraySegment<Byte> ReadToEnd(Stream stream) { }

	[AsyncStateMachine(typeof(<ReadToEndAsync>d__77))]
	private static Task<ArraySegment`1<Byte>> ReadToEndAsync(Stream stream, CancellationToken cancellationToken) { }

	internal bool TextEquals(int index, ReadOnlySpan<Char> otherText, bool isPropertyName) { }

	internal bool TextEquals(int index, ReadOnlySpan<Byte> otherUtf8Text, bool isPropertyName, bool shouldUnescape) { }

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<Char> propertyName, out JsonElement value) { }

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<Byte> propertyName, out JsonElement value) { }

	private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<Byte> propertyName, out JsonElement value) { }

	internal bool TryGetValue(int index, out ushort value) { }

	internal bool TryGetValue(int index, out int value) { }

	internal bool TryGetValue(int index, out uint value) { }

	internal bool TryGetValue(int index, out long value) { }

	internal bool TryGetValue(int index, out ulong value) { }

	internal bool TryGetValue(int index, out double value) { }

	internal bool TryGetValue(int index, out float value) { }

	internal bool TryGetValue(int index, out decimal value) { }

	internal bool TryGetValue(int index, out DateTime value) { }

	internal bool TryGetValue(int index, out DateTimeOffset value) { }

	internal bool TryGetValue(int index, out Guid value) { }

	internal bool TryGetValue(int index, out sbyte value) { }

	internal bool TryGetValue(int index, out Byte[] value) { }

	internal bool TryGetValue(int index, out byte value) { }

	internal bool TryGetValue(int index, out short value) { }

	[NullableContext(2)]
	public static bool TryParseValue(ref Utf8JsonReader reader, out JsonDocument document) { }

	internal static bool TryParseValue(ref Utf8JsonReader reader, out JsonDocument document, bool shouldThrow, bool useArrayPools) { }

	private ReadOnlySpan<Byte> UnescapeString(in DbRow row, out ArraySegment<Byte>& rented) { }

	private void WriteComplexElement(int index, Utf8JsonWriter writer) { }

	internal void WriteElementTo(int index, Utf8JsonWriter writer) { }

	private void WritePropertyName(in DbRow row, Utf8JsonWriter writer) { }

	private void WriteString(in DbRow row, Utf8JsonWriter writer) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}

