namespace System.Text.Encodings.Web;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JavaScriptEncoder : TextEncoder
{

	public static JavaScriptEncoder Default
	{
		 get { } //Length: 78
	}

	public static JavaScriptEncoder UnsafeRelaxedJsonEscaping
	{
		 get { } //Length: 79
	}

	protected JavaScriptEncoder() { }

	public static JavaScriptEncoder Create(TextEncoderSettings settings) { }

	public static JavaScriptEncoder Create(UnicodeRange[] allowedRanges) { }

	public static JavaScriptEncoder get_Default() { }

	public static JavaScriptEncoder get_UnsafeRelaxedJsonEscaping() { }

}

