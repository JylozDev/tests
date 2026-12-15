namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct Utf8JsonReader
{
	[IsReadOnly]
	private struct PartialStateForRollback
	{
		public readonly long _prevTotalConsumed; //Field offset: 0x0
		public readonly long _prevBytePositionInLine; //Field offset: 0x8
		public readonly int _prevConsumed; //Field offset: 0x10
		public readonly SequencePosition _prevCurrentPosition; //Field offset: 0x18

		public PartialStateForRollback(long totalConsumed, long bytePositionInLine, int consumed, SequencePosition currentPosition) { }

		public SequencePosition GetStartPosition(int offset = 0) { }

	}

	private ReadOnlySpan<Byte> _buffer; //Field offset: 0x0
	private readonly bool _isFinalBlock; //Field offset: 0x10
	private readonly bool _isInputSequence; //Field offset: 0x11
	private long _lineNumber; //Field offset: 0x18
	private long _bytePositionInLine; //Field offset: 0x20
	private int _consumed; //Field offset: 0x28
	private bool _inObject; //Field offset: 0x2C
	private bool _isNotPrimitive; //Field offset: 0x2D
	private JsonTokenType _tokenType; //Field offset: 0x2E
	private JsonTokenType _previousTokenType; //Field offset: 0x2F
	private JsonReaderOptions _readerOptions; //Field offset: 0x30
	private BitStack _bitStack; //Field offset: 0x38
	private long _totalConsumed; //Field offset: 0x50
	private bool _isLastSegment; //Field offset: 0x58
	private readonly bool _isMultiSegment; //Field offset: 0x59
	private bool _trailingCommaBeforeComment; //Field offset: 0x5A
	private SequencePosition _nextPosition; //Field offset: 0x60
	private SequencePosition _currentPosition; //Field offset: 0x70
	private readonly ReadOnlySequence<Byte> _sequence; //Field offset: 0x80
	[CompilerGenerated]
	private ReadOnlySpan<Byte> <ValueSpan>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private long <TokenStartIndex>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <HasValueSequence>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <ValueIsEscaped>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	private ReadOnlySequence<Byte> <ValueSequence>k__BackingField; //Field offset: 0xB8

	public long BytesConsumed
	{
		[IsReadOnly]
		 get { } //Length: 9
	}

	public int CurrentDepth
	{
		[IsReadOnly]
		 get { } //Length: 38
	}

	public JsonReaderState CurrentState
	{
		[IsReadOnly]
		 get { } //Length: 135
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(1)]
	private string DebuggerDisplay
	{
		private get { } //Length: 167
	}

	[Nullable(1)]
	private string DebugTokenType
	{
		private get { } //Length: 196
	}

	public private bool HasValueSequence
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool IsFinalBlock
	{
		[IsReadOnly]
		 get { } //Length: 5
	}

	internal bool IsInArray
	{
		internal get { } //Length: 8
	}

	private bool IsLastSpan
	{
		private get { } //Length: 22
	}

	internal ReadOnlySequence<Byte> OriginalSequence
	{
		internal get { } //Length: 27
	}

	internal ReadOnlySpan<Byte> OriginalSpan
	{
		internal get { } //Length: 137
	}

	public SequencePosition Position
	{
		[IsReadOnly]
		 get { } //Length: 196
	}

	public private long TokenStartIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public JsonTokenType TokenType
	{
		[IsReadOnly]
		 get { } //Length: 1241
	}

	public private bool ValueIsEscaped
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int ValueLength
	{
		[IsReadOnly]
		internal get { } //Length: 983
	}

	public private ReadOnlySequence<Byte> ValueSequence
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 27
		[CompilerGenerated]
		private set { } //Length: 37
	}

	public private ReadOnlySpan<Byte> ValueSpan
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 14
		[CompilerGenerated]
		private set { } //Length: 11
	}

	public Utf8JsonReader(ReadOnlySequence<Byte> jsonData, bool isFinalBlock, JsonReaderState state) { }

	public Utf8JsonReader(ReadOnlySequence<Byte> jsonData, JsonReaderOptions options = null) { }

	public Utf8JsonReader(ReadOnlySpan<Byte> jsonData, JsonReaderOptions options = null) { }

	public Utf8JsonReader(ReadOnlySpan<Byte> jsonData, bool isFinalBlock, JsonReaderState state) { }

	private PartialStateForRollback CaptureState() { }

	private bool CheckLiteral(ReadOnlySpan<Byte> span, ReadOnlySpan<Byte> literal) { }

	private bool CheckLiteralMultiSegment(ReadOnlySpan<Byte> span, ReadOnlySpan<Byte> literal, out int consumed) { }

	[IsReadOnly]
	private bool CompareToSequence(ReadOnlySpan<Byte> other) { }

	private bool ConsumeComment() { }

	private ConsumeNumberResult ConsumeDecimalDigits(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeDecimalDigitsMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private ConsumeNumberResult ConsumeIntegerDigits(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeIntegerDigitsMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private bool ConsumeLiteral(ReadOnlySpan<Byte> literal, JsonTokenType tokenType) { }

	private bool ConsumeLiteralMultiSegment(ReadOnlySpan<Byte> literal, JsonTokenType tokenType) { }

	private bool ConsumeMultiLineComment(ReadOnlySpan<Byte> localBuffer, int previousConsumed) { }

	private ConsumeNumberResult ConsumeNegativeSign(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeNegativeSignMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private ConsumeTokenResult ConsumeNextToken(byte marker) { }

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentToken() { }

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentTokenMultiSegment() { }

	private ConsumeTokenResult ConsumeNextTokenMultiSegment(byte marker) { }

	private bool ConsumeNextTokenOrRollback(byte marker) { }

	private bool ConsumeNextTokenOrRollbackMultiSegment(byte marker) { }

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkipped(byte marker) { }

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkippedMultiSegment(byte marker) { }

	private bool ConsumeNumber() { }

	private bool ConsumeNumberMultiSegment() { }

	private bool ConsumePropertyName() { }

	private bool ConsumePropertyNameMultiSegment() { }

	private ConsumeNumberResult ConsumeSign(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeSignMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	private bool ConsumeSingleLineComment(ReadOnlySpan<Byte> localBuffer, int previousConsumed) { }

	private bool ConsumeString() { }

	private bool ConsumeStringAndValidate(ReadOnlySpan<Byte> data, int idx) { }

	private bool ConsumeStringAndValidateMultiSegment(ReadOnlySpan<Byte> data, int idx) { }

	private bool ConsumeStringMultiSegment() { }

	private bool ConsumeStringNextSegment() { }

	private bool ConsumeValue(byte marker) { }

	private bool ConsumeValueMultiSegment(byte marker) { }

	private ConsumeNumberResult ConsumeZero(ref ReadOnlySpan<Byte>& data, ref int i) { }

	private ConsumeNumberResult ConsumeZeroMultiSegment(ref ReadOnlySpan<Byte>& data, ref int i, in PartialStateForRollback rollBackState) { }

	[IsReadOnly]
	public int CopyString(Span<Char> destination) { }

	[IsReadOnly]
	public int CopyString(Span<Byte> utf8Destination) { }

	[IsReadOnly]
	internal int CopyValue(Span<Byte> utf8Destination) { }

	[IsReadOnly]
	internal int CopyValue(Span<Char> destination) { }

	private void EndArray() { }

	private void EndObject() { }

	private int FindLineSeparator(ReadOnlySpan<Byte> localBuffer) { }

	private int FindLineSeparatorMultiSegment(ReadOnlySpan<Byte> localBuffer, ref int dangerousLineSeparatorBytesConsumed) { }

	private static int FindMismatch(ReadOnlySpan<Byte> span, ReadOnlySpan<Byte> literal) { }

	[IsReadOnly]
	public long get_BytesConsumed() { }

	[IsReadOnly]
	public int get_CurrentDepth() { }

	[IsReadOnly]
	public JsonReaderState get_CurrentState() { }

	private string get_DebuggerDisplay() { }

	private string get_DebugTokenType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_HasValueSequence() { }

	[IsReadOnly]
	public bool get_IsFinalBlock() { }

	internal bool get_IsInArray() { }

	private bool get_IsLastSpan() { }

	internal ReadOnlySequence<Byte> get_OriginalSequence() { }

	internal ReadOnlySpan<Byte> get_OriginalSpan() { }

	[IsReadOnly]
	public SequencePosition get_Position() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_TokenStartIndex() { }

	[IsReadOnly]
	public JsonTokenType get_TokenType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_ValueIsEscaped() { }

	[IsReadOnly]
	internal int get_ValueLength() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySequence<Byte> get_ValueSequence() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<Byte> get_ValueSpan() { }

	public bool GetBoolean() { }

	public byte GetByte() { }

	[NullableContext(1)]
	public Byte[] GetBytesFromBase64() { }

	internal byte GetByteWithQuotes() { }

	[NullableContext(1)]
	public string GetComment() { }

	public DateTime GetDateTime() { }

	internal DateTime GetDateTimeNoValidation() { }

	public DateTimeOffset GetDateTimeOffset() { }

	internal DateTimeOffset GetDateTimeOffsetNoValidation() { }

	public decimal GetDecimal() { }

	internal decimal GetDecimalWithQuotes() { }

	public double GetDouble() { }

	internal double GetDoubleFloatingPointConstant() { }

	internal double GetDoubleWithQuotes() { }

	public Guid GetGuid() { }

	internal Guid GetGuidNoValidation() { }

	public short GetInt16() { }

	internal short GetInt16WithQuotes() { }

	public int GetInt32() { }

	internal int GetInt32WithQuotes() { }

	public long GetInt64() { }

	internal long GetInt64WithQuotes() { }

	private JsonException GetInvalidLiteralMultiSegment(ReadOnlySpan<Byte> span) { }

	private bool GetNextSpan() { }

	[CLSCompliant(False)]
	public sbyte GetSByte() { }

	internal sbyte GetSByteWithQuotes() { }

	public float GetSingle() { }

	internal float GetSingleFloatingPointConstant() { }

	internal float GetSingleWithQuotes() { }

	[NullableContext(2)]
	public string GetString() { }

	[CLSCompliant(False)]
	public ushort GetUInt16() { }

	internal ushort GetUInt16WithQuotes() { }

	[CLSCompliant(False)]
	public uint GetUInt32() { }

	internal uint GetUInt32WithQuotes() { }

	[CLSCompliant(False)]
	public ulong GetUInt64() { }

	internal ulong GetUInt64WithQuotes() { }

	private ReadOnlySpan<Byte> GetUnescapedSpan() { }

	private bool HasMoreData(ExceptionResource resource) { }

	private bool HasMoreData() { }

	private bool HasMoreDataMultiSegment(ExceptionResource resource) { }

	private bool HasMoreDataMultiSegment() { }

	private static bool IsTokenTypeString(JsonTokenType tokenType) { }

	[IsReadOnly]
	private bool MatchNotPossible(int charTextLength) { }

	[IsReadOnly]
	private bool MatchNotPossibleSequence(int charTextLength) { }

	public bool Read() { }

	private bool ReadFirstToken(byte first) { }

	private bool ReadFirstTokenMultiSegment(byte first) { }

	private bool ReadMultiSegment() { }

	private bool ReadSingleSegment() { }

	private void RollBackState(in PartialStateForRollback state, bool isError = false) { }

	[CompilerGenerated]
	private void set_HasValueSequence(bool value) { }

	[CompilerGenerated]
	private void set_TokenStartIndex(long value) { }

	[CompilerGenerated]
	private void set_ValueIsEscaped(bool value) { }

	[CompilerGenerated]
	private void set_ValueSequence(ReadOnlySequence<Byte> value) { }

	[CompilerGenerated]
	private void set_ValueSpan(ReadOnlySpan<Byte> value) { }

	public void Skip() { }

	private bool SkipAllComments(ref byte marker, ExceptionResource resource) { }

	private bool SkipAllComments(ref byte marker) { }

	private bool SkipAllCommentsMultiSegment(ref byte marker, ExceptionResource resource) { }

	private bool SkipAllCommentsMultiSegment(ref byte marker) { }

	private bool SkipComment() { }

	private bool SkipCommentMultiSegment(out int tailBytesToIgnore) { }

	private void SkipHelper() { }

	private bool SkipMultiLineComment(ReadOnlySpan<Byte> localBuffer, out int idx) { }

	private bool SkipMultiLineCommentMultiSegment(ReadOnlySpan<Byte> localBuffer) { }

	private bool SkipOrConsumeCommentMultiSegmentWithRollback() { }

	private bool SkipSingleLineComment(ReadOnlySpan<Byte> localBuffer, out int idx) { }

	private bool SkipSingleLineCommentMultiSegment(ReadOnlySpan<Byte> localBuffer, out int tailBytesToSkip) { }

	private void SkipWhiteSpace() { }

	private void SkipWhiteSpaceMultiSegment() { }

	private void StartArray() { }

	private void StartObject() { }

	[IsReadOnly]
	private bool TextEqualsHelper(ReadOnlySpan<Byte> otherUtf8Text) { }

	private void ThrowInvalidLiteral(ReadOnlySpan<Byte> span) { }

	private void ThrowOnDangerousLineSeparator(ReadOnlySpan<Byte> localBuffer) { }

	private void ThrowOnDangerousLineSeparatorMultiSegment(ReadOnlySpan<Byte> localBuffer, ref int dangerousLineSeparatorBytesConsumed) { }

	[IsReadOnly]
	private bool TryCopyEscapedString(Span<Byte> destination, out int bytesWritten) { }

	public bool TryGetByte(out byte value) { }

	internal static bool TryGetByteCore(out byte value, ReadOnlySpan<Byte> span) { }

	[NullableContext(2)]
	public bool TryGetBytesFromBase64(out Byte[] value) { }

	public bool TryGetDateTime(out DateTime value) { }

	internal bool TryGetDateTimeCore(out DateTime value) { }

	public bool TryGetDateTimeOffset(out DateTimeOffset value) { }

	internal bool TryGetDateTimeOffsetCore(out DateTimeOffset value) { }

	public bool TryGetDecimal(out decimal value) { }

	internal static bool TryGetDecimalCore(out decimal value, ReadOnlySpan<Byte> span) { }

	public bool TryGetDouble(out double value) { }

	public bool TryGetGuid(out Guid value) { }

	internal bool TryGetGuidCore(out Guid value) { }

	public bool TryGetInt16(out short value) { }

	internal static bool TryGetInt16Core(out short value, ReadOnlySpan<Byte> span) { }

	public bool TryGetInt32(out int value) { }

	internal static bool TryGetInt32Core(out int value, ReadOnlySpan<Byte> span) { }

	public bool TryGetInt64(out long value) { }

	internal static bool TryGetInt64Core(out long value, ReadOnlySpan<Byte> span) { }

	private bool TryGetNumber(ReadOnlySpan<Byte> data, out int consumed) { }

	private bool TryGetNumberMultiSegment(ReadOnlySpan<Byte> data, out int consumed) { }

	[CLSCompliant(False)]
	public bool TryGetSByte(out sbyte value) { }

	internal static bool TryGetSByteCore(out sbyte value, ReadOnlySpan<Byte> span) { }

	public bool TryGetSingle(out float value) { }

	[CLSCompliant(False)]
	public bool TryGetUInt16(out ushort value) { }

	internal static bool TryGetUInt16Core(out ushort value, ReadOnlySpan<Byte> span) { }

	[CLSCompliant(False)]
	public bool TryGetUInt32(out uint value) { }

	internal static bool TryGetUInt32Core(out uint value, ReadOnlySpan<Byte> span) { }

	[CLSCompliant(False)]
	public bool TryGetUInt64(out ulong value) { }

	internal static bool TryGetUInt64Core(out ulong value, ReadOnlySpan<Byte> span) { }

	public bool TrySkip() { }

	private bool TrySkipHelper() { }

	[IsReadOnly]
	private bool UnescapeAndCompare(ReadOnlySpan<Byte> other) { }

	[IsReadOnly]
	private bool UnescapeSequenceAndCompare(ReadOnlySpan<Byte> other) { }

	private void UpdateBitStackOnEndToken() { }

	private bool ValidateHexDigits(ReadOnlySpan<Byte> data, int idx) { }

	private bool ValidateStateAtEndOfData() { }

	[IsReadOnly]
	public bool ValueTextEquals(ReadOnlySpan<Byte> utf8Text) { }

	[IsReadOnly]
	[NullableContext(2)]
	public bool ValueTextEquals(string text) { }

	[IsReadOnly]
	public bool ValueTextEquals(ReadOnlySpan<Char> text) { }

}

