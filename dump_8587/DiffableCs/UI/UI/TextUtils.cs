namespace UI;

[Extension]
public static class TextUtils
{
	private static readonly CultureInfo _culture; //Field offset: 0x0

	private static TextUtils() { }

	[Extension]
	public static void SetReference(LocalizeStringEvent localizeStringEvent, IText reference) { }

	[Extension]
	public static string ToDecimalText(int num) { }

	[Extension]
	public static string ToDecimalText(long num) { }

}

