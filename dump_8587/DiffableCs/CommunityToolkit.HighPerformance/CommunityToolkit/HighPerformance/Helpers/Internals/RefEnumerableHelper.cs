namespace CommunityToolkit.HighPerformance.Helpers.Internals;

[Nullable(0)]
[NullableContext(1)]
internal static class RefEnumerableHelper
{

	public static void Clear(ref T r0, IntPtr length, IntPtr step) { }

	public static void CopyFrom(ref T sourceRef, ref T destinationRef, IntPtr length, IntPtr sourceStep) { }

	public static void CopyTo(ref T sourceRef, ref T destinationRef, IntPtr length, IntPtr sourceStep) { }

	public static void CopyTo(ref T sourceRef, ref T destinationRef, IntPtr length, IntPtr sourceStep, IntPtr destinationStep) { }

	public static void Fill(ref T r0, IntPtr length, IntPtr step, T value) { }

}

