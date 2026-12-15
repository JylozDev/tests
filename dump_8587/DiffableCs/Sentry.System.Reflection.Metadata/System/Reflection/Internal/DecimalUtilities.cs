namespace System.Reflection.Internal;

[Extension]
internal static class DecimalUtilities
{

	[Extension]
	public static void GetBits(decimal value, out bool isNegative, out byte scale, out uint low, out uint mid, out uint high) { }

	[Extension]
	public static int GetScale(decimal value) { }

}

