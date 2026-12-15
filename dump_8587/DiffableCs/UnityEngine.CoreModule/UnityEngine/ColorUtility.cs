namespace UnityEngine;

[NativeHeader("Runtime/Math/ColorUtility.h")]
public class ColorUtility
{

	private static ReadOnlySpan<String> HtmlColorNames
	{
		private get { } //Length: 1163
	}

	private static ReadOnlySpan<Color32> HtmlColorValues
	{
		private get { } //Length: 682
	}

	private static ReadOnlySpan<String> get_HtmlColorNames() { }

	private static ReadOnlySpan<Color32> get_HtmlColorValues() { }

	private static int HexDigitValue(char c) { }

	private static bool IsHexString(ReadOnlySpan<Char> span) { }

	public static string ToHtmlStringRGB(Color color) { }

	public static string ToHtmlStringRGB(in Color color) { }

	public static string ToHtmlStringRGBA(Color color) { }

	public static string ToHtmlStringRGBA(in Color color) { }

	private static bool TryHexToByte(ReadOnlySpan<Char> span, out byte result) { }

	private static bool TryParseHexColor(ReadOnlySpan<Char> hex, out Color color) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static bool TryParseHtmlString(ReadOnlySpan<Char> input, out Color color) { }

}

