namespace System.Text.Encodings.Web;

internal sealed class OptimizedInboxTextEncoder
{
	private struct AsciiPreescapedData
	{
		[CompilerGenerated]
		[UnsafeValueType]
		internal struct <Data>e__FixedBuffer
		{
			public ulong FixedElementField; //Field offset: 0x0

		}

		[FixedBuffer(typeof(ulong), 128)]
		private <Data>e__FixedBuffer Data; //Field offset: 0x0

		internal void PopulatePreescapedData(in AllowedBmpCodePointsBitmap allowedCodePointsBmp, ScalarEscaperBase innerEncoder) { }

		[IsReadOnly]
		internal bool TryGetPreescapedData(uint codePoint, out ulong preescapedData) { }

	}

	private readonly AsciiPreescapedData _asciiPreescapedData; //Field offset: 0x10
	private readonly AllowedBmpCodePointsBitmap _allowedBmpCodePoints; //Field offset: 0x410
	private readonly ScalarEscaperBase _scalarEscaper; //Field offset: 0x2410

	internal OptimizedInboxTextEncoder(ScalarEscaperBase scalarEscaper, in AllowedBmpCodePointsBitmap allowedCodePointsBmp, bool forbidHtmlSensitiveCharacters = true, ReadOnlySpan<Char> extraCharactersToEscape = null) { }

	private void _AssertThisNotNull() { }

	public OperationStatus Encode(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock) { }

	public OperationStatus EncodeUtf8(ReadOnlySpan<Byte> source, Span<Byte> destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	[Obsolete("FindFirstCharacterToEncode has been deprecated. It should only be used by the TextEncoder adapter.")]
	public int FindFirstCharacterToEncode(Char* text, int textLength) { }

	public int GetIndexOfFirstByteToEncode(ReadOnlySpan<Byte> data) { }

	public int GetIndexOfFirstCharToEncode(ReadOnlySpan<Char> data) { }

	public bool IsScalarValueAllowed(Rune value) { }

	[Obsolete("TryEncodeUnicodeScalar has been deprecated. It should only be used by the TextEncoder adapter.")]
	public bool TryEncodeUnicodeScalar(int unicodeScalar, Char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

}

