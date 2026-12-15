namespace System.Text.Encodings.Web;

internal abstract class TextEncoder
{
	private const int EncodeStartingOutputBufferSize = 1024; //Field offset: 0x0

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract int MaxOutputCharactersPerInputCharacter
	{
		 get { } //Length: 0
	}

	protected TextEncoder() { }

	public override OperationStatus Encode(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock = true) { }

	[NullableContext(1)]
	public override void Encode(TextWriter output, Char[] value, int startIndex, int characterCount) { }

	[NullableContext(1)]
	public override void Encode(TextWriter output, string value, int startIndex, int characterCount) { }

	[NullableContext(1)]
	public override string Encode(string value) { }

	[NullableContext(1)]
	public void Encode(TextWriter output, string value) { }

	private void EncodeCore(TextWriter output, ReadOnlySpan<Char> value) { }

	override OperationStatus EncodeCore(ReadOnlySpan<Char> source, Span<Char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock) { }

	private string EncodeToNewString(ReadOnlySpan<Char> value, int indexOfFirstCharToEncode) { }

	public override OperationStatus EncodeUtf8(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock = true) { }

	override OperationStatus EncodeUtf8Core(ReadOnlySpan<Byte> utf8Source, Span<Byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock) { }

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract int FindFirstCharacterToEncode(Char* text, int textLength) { }

	override int FindFirstCharacterToEncode(ReadOnlySpan<Char> text) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<Byte> utf8Text) { }

	public abstract int get_MaxOutputCharactersPerInputCharacter() { }

	[DoesNotReturn]
	private static void ThrowArgumentException_MaxOutputCharsPerInputChar() { }

	internal static bool TryCopyCharacters(string source, Span<Char> destination, out int numberOfCharactersWritten) { }

	private bool TryEncodeUnicodeScalar(uint unicodeScalar, Span<Char> buffer, out int charsWritten) { }

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool TryEncodeUnicodeScalar(int unicodeScalar, Char* buffer, int bufferLength, out int numberOfCharactersWritten) { }

	private bool TryEncodeUnicodeScalarUtf8(uint unicodeScalar, Span<Char> utf16ScratchBuffer, Span<Byte> utf8Destination, out int bytesWritten) { }

	internal static bool TryWriteScalarAsChar(int unicodeScalar, Span<Char> destination, out int numberOfCharactersWritten) { }

	private static void ValidateRanges(int startIndex, int characterCount, int actualInputLength) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool WillEncode(int unicodeScalar) { }

}

