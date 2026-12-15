namespace Tayx.Graphy.Utils.NumString;

[Extension]
public static class G_FloatString
{
	private const string m_floatFormat = "0.0"; //Field offset: 0x0
	private static float m_decimalMultiplier; //Field offset: 0x0
	private static String[] m_negativeBuffer; //Field offset: 0x8
	private static String[] m_positiveBuffer; //Field offset: 0x10

	public static float MaxValue
	{
		 get { } //Length: 168
	}

	public static float MinValue
	{
		 get { } //Length: 175
	}

	private static G_FloatString() { }

	public static void Dispose() { }

	[Extension]
	private static float FromIndex(int i) { }

	public static float get_MaxValue() { }

	public static float get_MinValue() { }

	public static void Init(float minNegativeValue, float maxPositiveValue) { }

	[Extension]
	public static float ToFloat(int i) { }

	[Extension]
	private static int ToIndex(float f) { }

	[Extension]
	public static int ToInt(float f) { }

	[Extension]
	public static string ToStringNonAlloc(float value) { }

	[Extension]
	public static string ToStringNonAlloc(float value, string format) { }

}

