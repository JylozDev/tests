namespace System.Text.Encodings.Web;

[Nullable(0)]
[NullableContext(1)]
internal abstract class UrlEncoder : TextEncoder
{

	public static UrlEncoder Default
	{
		 get { } //Length: 78
	}

	protected UrlEncoder() { }

	public static UrlEncoder Create(TextEncoderSettings settings) { }

	public static UrlEncoder Create(UnicodeRange[] allowedRanges) { }

	public static UrlEncoder get_Default() { }

}

