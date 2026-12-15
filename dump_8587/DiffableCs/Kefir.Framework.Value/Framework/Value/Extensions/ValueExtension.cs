namespace Framework.Value.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ValueExtension
{

	[Extension]
	public static bool AsBool(IValue self, bool defaultValue) { }

	[Extension]
	public static byte AsByte(IValue self, byte defaultValue) { }

	[Extension]
	public static Byte[] AsByteArray(IValue self, Byte[] defaultValue) { }

	[Extension]
	public static double AsDouble(IValue self, double defaultValue) { }

	[Extension]
	public static float AsFloat(IValue self, float defaultValue) { }

	[Extension]
	public static int AsInt(IValue self, int defaultValue) { }

	[Extension]
	public static IReadOnlyList<IValue> AsList(IValue self, IReadOnlyList<IValue> defaultValue) { }

	[Extension]
	public static long AsLong(IValue self, long defaultValue) { }

	[Extension]
	public static short AsShort(IValue self, short defaultValue) { }

	[Extension]
	[NullableContext(2)]
	public static string AsString(IValue self, string defaultValue) { }

}

