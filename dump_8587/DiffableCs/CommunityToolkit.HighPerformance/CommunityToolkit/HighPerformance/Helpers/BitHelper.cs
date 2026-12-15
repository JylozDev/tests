namespace CommunityToolkit.HighPerformance.Helpers;

public static class BitHelper
{

	public static uint ExtractRange(uint value, byte start, byte length) { }

	public static ulong ExtractRange(ulong value, byte start, byte length) { }

	public static bool HasByteEqualTo(ulong value, byte target) { }

	public static bool HasByteEqualTo(uint value, byte target) { }

	public static bool HasFlag(ulong value, int n) { }

	public static bool HasFlag(uint value, int n) { }

	public static bool HasLookupFlag(ulong table, int x, int min = 0) { }

	public static bool HasLookupFlag(uint table, int x, int min = 0) { }

	public static bool HasZeroByte(uint value) { }

	public static bool HasZeroByte(ulong value) { }

	public static void SetFlag(ref uint value, int n, bool flag) { }

	public static uint SetFlag(uint value, int n, bool flag) { }

	public static void SetFlag(ref ulong value, int n, bool flag) { }

	public static ulong SetFlag(ulong value, int n, bool flag) { }

	public static void SetRange(ref ulong value, byte start, byte length, ulong flags) { }

	public static void SetRange(ref uint value, byte start, byte length, uint flags) { }

	public static uint SetRange(uint value, byte start, byte length, uint flags) { }

	public static ulong SetRange(ulong value, byte start, byte length, ulong flags) { }

}

