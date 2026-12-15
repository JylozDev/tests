namespace Tayx.Graphy.Utils.NumString;

[Extension]
public static class G_IntString
{
	private static String[] m_negativeBuffer; //Field offset: 0x0
	private static String[] m_positiveBuffer; //Field offset: 0x8

	public static int MaxValue
	{
		 get { } //Length: 92
	}

	public static int MinValue
	{
		 get { } //Length: 96
	}

	private static G_IntString() { }

	public static void Dispose() { }

	public static int get_MaxValue() { }

	public static int get_MinValue() { }

	public static void Init(int minNegativeValue, int maxPositiveValue) { }

	[Extension]
	public static string ToStringNonAlloc(int value) { }

}

