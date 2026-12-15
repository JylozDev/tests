namespace CommunityToolkit.HighPerformance.Helpers.Internals;

internal static class SpanHelper
{

	private static IntPtr CastToNativeInt(T value) { }

	[NullableContext(1)]
	public static IntPtr Count(ref T r0, IntPtr length, T value) { }

	[NullableContext(1)]
	private static IntPtr CountSequential(ref T r0, IntPtr length, T value) { }

	private static IntPtr CountSimd(ref T r0, IntPtr length, T value) { }

	[NullableContext(1)]
	public static int GetDjb2HashCode(ref T r0, IntPtr length) { }

	public static int GetDjb2LikeByteHash(ref byte r0, IntPtr length) { }

	private static IntPtr GetUpperBound() { }

}

