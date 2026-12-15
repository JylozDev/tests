namespace System.Text.Encodings.Web;

internal sealed class DefaultHtmlEncoder : HtmlEncoder
{
	private sealed class EscaperImplementation : ScalarEscaperBase
	{
		internal static readonly EscaperImplementation Singleton; //Field offset: 0x0

		private static EscaperImplementation() { }

		private EscaperImplementation() { }

		[CompilerGenerated]
		internal static int <EncodeUtf16>g__TryEncodeScalarAsHex|3_0(object this, uint scalarValue, Span<Char> destination) { }

		[CompilerGenerated]
		internal static int <EncodeUtf8>g__TryEncodeScalarAsHex|2_0(object this, uint scalarValue, Span<Byte> destination) { }

		internal virtual int EncodeUtf16(Rune value, Span<Char> destination) { }

		internal virtual int EncodeUtf8(Rune value, Span<Byte> destination) { }

	}

	internal static readonly DefaultHtmlEncoder BasicLatinSingleton; //Field offset: 0x0
	private readonly OptimizedInboxTextEncoder _innerEncoder; //Field offset: 0x10

	public virtual int MaxOutputCharactersPerInputCharacter
	{
		 get { } //Length: 6
	}

	private static DefaultHtmlEncoder() { }

	internal DefaultHtmlEncoder(TextEncoderSettings settings) { }

	virtual OperationStatus EncodeCore(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock) { }

	virtual OperationStatus EncodeUtf8Core(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	virtual int FindFirstCharacterToEncode(ReadOnlySpan<Char> text) { }

	public virtual int FindFirstCharacterToEncode(Char* text, int textLength) { }

	public virtual int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<Byte> utf8Text) { }

	public virtual int get_MaxOutputCharactersPerInputCharacter() { }

	public virtual bool TryEncodeUnicodeScalar(int unicodeScalar, Char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	public virtual bool WillEncode(int unicodeScalar) { }

}

