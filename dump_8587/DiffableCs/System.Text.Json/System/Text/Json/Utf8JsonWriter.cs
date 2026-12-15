namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class Utf8JsonWriter : IDisposable, IAsyncDisposable
{
	[CompilerGenerated]
	private struct <DisposeAsync>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Utf8JsonWriter <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Utf8JsonWriter <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public enum EnclosingContainerType : byte
	{
		None = 0,
		Object = 5,
		Array = 16,
		Utf8StringSequence = 32,
		Utf16StringSequence = 48,
		Base64StringSequence = 64,
	}

	private static readonly Char[] s_singleLineCommentDelimiter; //Field offset: 0x0
	private IBufferWriter<Byte> _output; //Field offset: 0x10
	private Stream _stream; //Field offset: 0x18
	private ArrayBufferWriter<Byte> _arrayBufferWriter; //Field offset: 0x20
	private Memory<Byte> _memory; //Field offset: 0x28
	private EnclosingContainerType _enclosingContainer; //Field offset: 0x38
	private bool _commentAfterNoneOrPropertyName; //Field offset: 0x39
	private JsonTokenType _tokenType; //Field offset: 0x3A
	private BitStack _bitStack; //Field offset: 0x40
	private Byte[] _partialStringData; //Field offset: 0x58
	private byte _partialStringDataLength; //Field offset: 0x60
	private int _currentDepth; //Field offset: 0x64
	private JsonWriterOptions _options; //Field offset: 0x68
	private byte _indentByte; //Field offset: 0x78
	private int _indentLength; //Field offset: 0x7C
	private int _newLineLength; //Field offset: 0x80
	[CompilerGenerated]
	private int <BytesPending>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private long <BytesCommitted>k__BackingField; //Field offset: 0x88

	public private long BytesCommitted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int BytesPending
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool CanWriteValue
	{
		private get { } //Length: 20
	}

	public int CurrentDepth
	{
		 get { } //Length: 8
	}

	private int Indentation
	{
		private get { } //Length: 12
	}

	private bool IsWritingPartialString
	{
		private get { } //Length: 1020
	}

	internal JsonTokenType TokenType
	{
		internal get { } //Length: 5
	}

	private static Utf8JsonWriter() { }

	private Utf8JsonWriter() { }

	[NullableContext(1)]
	public Utf8JsonWriter(IBufferWriter<Byte> bufferWriter, JsonWriterOptions options = null) { }

	[NullableContext(1)]
	public Utf8JsonWriter(Stream utf8Json, JsonWriterOptions options = null) { }

	private void Base64EncodeAndWrite(ReadOnlySpan<Byte> bytes, Span<Byte> output) { }

	private void CheckNotDisposed() { }

	internal static Utf8JsonWriter CreateEmptyInstanceForCaching() { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__76))]
	public override ValueTask DisposeAsync() { }

	private void FirstCallToGetMemory(int requiredSize) { }

	public void Flush() { }

	[AsyncStateMachine(typeof(<FlushAsync>d__77))]
	[NullableContext(1)]
	public Task FlushAsync(CancellationToken cancellationToken = null) { }

	[CompilerGenerated]
	public long get_BytesCommitted() { }

	[CompilerGenerated]
	public int get_BytesPending() { }

	private bool get_CanWriteValue() { }

	public int get_CurrentDepth() { }

	private int get_Indentation() { }

	private bool get_IsWritingPartialString() { }

	internal JsonTokenType get_TokenType() { }

	private void Grow(int requiredSize) { }

	[DoesNotReturn]
	private void OnValidateStartFailed() { }

	[DoesNotReturn]
	private void OnValidateWritingPropertyFailed() { }

	[DoesNotReturn]
	private void OnValidateWritingValueFailed() { }

	[NullableContext(1)]
	public void Reset(Stream utf8Json) { }

	internal void Reset(IBufferWriter<Byte> bufferWriter, JsonWriterOptions options) { }

	internal void ResetAllStateForCacheReuse() { }

	private void ResetHelper() { }

	[CompilerGenerated]
	private void set_BytesCommitted(long value) { }

	[CompilerGenerated]
	private void set_BytesPending(int value) { }

	private void SetFlagToAddListSeparatorBeforeNextItem() { }

	private void SetOptions(JsonWriterOptions options) { }

	[DoesNotReturn]
	private void ThrowInvalidOperationException(ExceptionResource resource) { }

	[DoesNotReturn]
	private void ThrowInvalidOperationException_DepthTooLarge() { }

	[DoesNotReturn]
	private void ThrowInvalidOperationException_MismatchedObjectArray(byte token) { }

	private void TranscodeAndWrite(ReadOnlySpan<Char> escapedPropertyName, Span<Byte> output) { }

	private void TranscodeAndWriteRawValue(ReadOnlySpan<Char> json, bool skipInputValidation) { }

	private static bool TryFormatDouble(double value, Span<Byte> destination, out int bytesWritten) { }

	private static bool TryFormatSingle(float value, Span<Byte> destination, out int bytesWritten) { }

	private void UpdateBitStackOnStart(byte token) { }

	private void ValidateEnd(byte token) { }

	private void ValidateStart() { }

	private void ValidateWritingProperty() { }

	private void ValidateWritingValue() { }

	private void WriteBase64ByOptions(ReadOnlySpan<Byte> bytes) { }

	private void WriteBase64Indented(ReadOnlySpan<Byte> bytes) { }

	private void WriteBase64Minimized(ReadOnlySpan<Byte> bytes) { }

	public void WriteBase64StringValue(ReadOnlySpan<Byte> bytes) { }

	public void WriteBoolean(JsonEncodedText propertyName, bool value) { }

	public void WriteBooleanValue(bool value) { }

	private void WriteEnd(byte token) { }

	public void WriteEndArray() { }

	private void WriteEndIndented(byte token) { }

	private void WriteEndMinimized(byte token) { }

	public void WriteEndObject() { }

	private void WriteEndSlow(byte token) { }

	internal void WriteFloatingPointConstant(double value) { }

	internal void WriteFloatingPointConstant(float value) { }

	private void WriteIndentation(Span<Byte> buffer, int indent) { }

	private void WriteLiteralByOptions(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteLiteralByOptions(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralHelper(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralIndented(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteLiteralMinimized(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Byte> value) { }

	private void WriteLiteralSection(ReadOnlySpan<Byte> escapedPropertyNameSection, ReadOnlySpan<Byte> value) { }

	private void WriteNewLine(Span<Byte> output) { }

	public void WriteNull(JsonEncodedText propertyName) { }

	internal void WriteNullSection(ReadOnlySpan<Byte> escapedPropertyNameSection) { }

	public void WriteNullValue() { }

	public void WriteNumber(JsonEncodedText propertyName, int value) { }

	public void WriteNumber(JsonEncodedText propertyName, long value) { }

	public void WriteNumber(JsonEncodedText propertyName, float value) { }

	public void WriteNumber(JsonEncodedText propertyName, double value) { }

	[CLSCompliant(False)]
	public void WriteNumber(JsonEncodedText propertyName, uint value) { }

	[CLSCompliant(False)]
	public void WriteNumber(JsonEncodedText propertyName, ulong value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Byte> utf8PropertyName, float value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Byte> utf8PropertyName, long value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Byte> utf8PropertyName, double value) { }

	private void WriteNumberByOptions(ReadOnlySpan<Byte> utf8PropertyName, ulong value) { }

	private void WriteNumberIndented(ReadOnlySpan<Byte> escapedPropertyName, long value) { }

	private void WriteNumberIndented(ReadOnlySpan<Byte> escapedPropertyName, float value) { }

	private void WriteNumberIndented(ReadOnlySpan<Byte> escapedPropertyName, ulong value) { }

	private void WriteNumberIndented(ReadOnlySpan<Byte> escapedPropertyName, double value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Byte> escapedPropertyName, double value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Byte> escapedPropertyName, long value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Byte> escapedPropertyName, float value) { }

	private void WriteNumberMinimized(ReadOnlySpan<Byte> escapedPropertyName, ulong value) { }

	internal void WriteNumberValue(ReadOnlySpan<Byte> utf8FormattedNumber) { }

	public void WriteNumberValue(decimal value) { }

	public void WriteNumberValue(double value) { }

	public void WriteNumberValue(float value) { }

	public void WriteNumberValue(int value) { }

	public void WriteNumberValue(long value) { }

	[CLSCompliant(False)]
	public void WriteNumberValue(ulong value) { }

	internal void WriteNumberValueAsString(float value) { }

	internal void WriteNumberValueAsString(double value) { }

	internal void WriteNumberValueAsString(ulong value) { }

	internal void WriteNumberValueAsString(long value) { }

	internal void WriteNumberValueAsString(decimal value) { }

	internal void WriteNumberValueAsStringUnescaped(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteNumberValueIndented(long value) { }

	private void WriteNumberValueIndented(ulong value) { }

	private void WriteNumberValueIndented(double value) { }

	private void WriteNumberValueIndented(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteNumberValueIndented(decimal value) { }

	private void WriteNumberValueIndented(float value) { }

	private void WriteNumberValueMinimized(ulong value) { }

	private void WriteNumberValueMinimized(decimal value) { }

	private void WriteNumberValueMinimized(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteNumberValueMinimized(double value) { }

	private void WriteNumberValueMinimized(long value) { }

	private void WriteNumberValueMinimized(float value) { }

	public void WritePropertyName(ReadOnlySpan<Byte> utf8PropertyName) { }

	internal void WritePropertyName(decimal value) { }

	internal void WritePropertyName(DateTimeOffset value) { }

	internal void WritePropertyName(double value) { }

	internal void WritePropertyName(ulong value) { }

	internal void WritePropertyName(uint value) { }

	internal void WritePropertyName(float value) { }

	internal void WritePropertyName(Guid value) { }

	internal void WritePropertyName(int value) { }

	internal void WritePropertyName(long value) { }

	public void WritePropertyName(JsonEncodedText propertyName) { }

	[NullableContext(1)]
	public void WritePropertyName(string propertyName) { }

	public void WritePropertyName(ReadOnlySpan<Char> propertyName) { }

	internal void WritePropertyName(DateTime value) { }

	internal void WritePropertyName(bool value) { }

	private void WritePropertyNameHelper(ReadOnlySpan<Byte> utf8PropertyName) { }

	internal void WritePropertyNameSection(ReadOnlySpan<Byte> escapedPropertyNameSection) { }

	private void WritePropertyNameUnescaped(ReadOnlySpan<Byte> utf8PropertyName) { }

	public void WriteRawValue(ReadOnlySpan<Byte> utf8Json, bool skipInputValidation = false) { }

	[NullableContext(1)]
	public void WriteRawValue(string json, bool skipInputValidation = false) { }

	private void WriteRawValueCore(ReadOnlySpan<Byte> utf8Json, bool skipInputValidation) { }

	private void WriteStart(byte token) { }

	public void WriteStartArray() { }

	private void WriteStartIndented(byte token) { }

	private void WriteStartMinimized(byte token) { }

	public void WriteStartObject() { }

	private void WriteStartSlow(byte token) { }

	public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<Char> value) { }

	[NullableContext(2)]
	public void WriteString(JsonEncodedText propertyName, string value) { }

	private void WriteStringByOptions(ReadOnlySpan<Char> value) { }

	private void WriteStringByOptions(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteStringByOptions(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<Byte> utf8PropertyName) { }

	private void WriteStringByOptionsPropertyName(ReadOnlySpan<Char> propertyName) { }

	private void WriteStringEscape(ReadOnlySpan<Char> value) { }

	private void WriteStringEscape(ReadOnlySpan<Byte> utf8Value) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<Char> propertyName, int firstEscapeIndexProp) { }

	private void WriteStringEscapeProperty(ReadOnlySpan<Byte> utf8PropertyName, int firstEscapeIndexProp) { }

	private void WriteStringEscapeValue(ReadOnlySpan<Char> value, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValue(ReadOnlySpan<Byte> utf8Value, int firstEscapeIndexVal) { }

	private void WriteStringEscapeValueOnly(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Char> value, int firstEscapeIndex) { }

	private void WriteStringHelperEscapeValue(ReadOnlySpan<Byte> utf8PropertyName, ReadOnlySpan<Char> value) { }

	private void WriteStringIndented(ReadOnlySpan<Byte> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringIndented(ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringIndentedPropertyName(ReadOnlySpan<Byte> escapedPropertyName) { }

	private void WriteStringIndentedPropertyName(ReadOnlySpan<Char> escapedPropertyName) { }

	private void WriteStringMinimized(ReadOnlySpan<Byte> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<Byte> escapedPropertyName, ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringMinimized(ReadOnlySpan<Char> escapedValue) { }

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<Char> escapedPropertyName) { }

	private void WriteStringMinimizedPropertyName(ReadOnlySpan<Byte> escapedPropertyName) { }

	private void WriteStringPropertyNameSection(ReadOnlySpan<Byte> escapedPropertyNameSection) { }

	[NullableContext(2)]
	public void WriteStringValue(string value) { }

	public void WriteStringValue(JsonEncodedText value) { }

	public void WriteStringValue(ReadOnlySpan<Byte> utf8Value) { }

	public void WriteStringValue(Guid value) { }

	public void WriteStringValue(DateTime value) { }

	public void WriteStringValue(DateTimeOffset value) { }

	public void WriteStringValue(ReadOnlySpan<Char> value) { }

	private void WriteStringValueIndented(DateTimeOffset value) { }

	private void WriteStringValueIndented(Guid value) { }

	private void WriteStringValueIndented(DateTime value) { }

	private void WriteStringValueMinimized(Guid value) { }

	private void WriteStringValueMinimized(DateTime value) { }

	private void WriteStringValueMinimized(DateTimeOffset value) { }

}

