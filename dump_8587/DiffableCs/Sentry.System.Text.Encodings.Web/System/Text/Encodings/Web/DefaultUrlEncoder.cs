namespace System.Text.Encodings.Web;

internal sealed class DefaultUrlEncoder : UrlEncoder
{
	private sealed class EscaperImplementation : ScalarEscaperBase
	{
		internal static readonly EscaperImplementation Singleton; //Field offset: 0x0

		private static EscaperImplementation() { }

		private EscaperImplementation() { }

		internal virtual int EncodeUtf16(Rune value, Span<Char> destination) { }

		internal virtual int EncodeUtf8(Rune value, Span<Byte> destination) { }

	}

	internal static readonly DefaultUrlEncoder BasicLatinSingleton; //Field offset: 0x0
	private readonly OptimizedInboxTextEncoder _innerEncoder; //Field offset: 0x10

	public virtual int MaxOutputCharactersPerInputCharacter
	{
		 get { } //Length: 6
	}

	private static DefaultUrlEncoder() { }

	internal DefaultUrlEncoder(TextEncoderSettings settings) { }

	virtual OperationStatus EncodeCore(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock) { }

	virtual OperationStatus EncodeUtf8Core(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	virtual int FindFirstCharacterToEncode(ReadOnlySpan<Char> text) { }

	public virtual int FindFirstCharacterToEncode(Char* text, int textLength) { }

	public virtual int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<Byte> utf8Text) { }

	public virtual int get_MaxOutputCharactersPerInputCharacter() { }

	public virtual bool TryEncodeUnicodeScalar(int unicodeScalar, Char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	public virtual bool WillEncode(int unicodeScalar) { }

}

