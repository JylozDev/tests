namespace System.Text.Encodings.Web;

[Nullable(0)]
[NullableContext(1)]
internal abstract class HtmlEncoder : TextEncoder
{

	public static HtmlEncoder Default
	{
		 get { } //Length: 78
	}

	protected HtmlEncoder() { }

	public static HtmlEncoder Create(TextEncoderSettings settings) { }

	public static HtmlEncoder Create(UnicodeRange[] allowedRanges) { }

	public static HtmlEncoder get_Default() { }

}

