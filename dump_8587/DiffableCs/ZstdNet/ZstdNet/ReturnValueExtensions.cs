namespace ZstdNet;

[Extension]
internal static class ReturnValueExtensions
{

	[Extension]
	public static UIntPtr EnsureZdictSuccess(UIntPtr returnValue) { }

	[Extension]
	public static UIntPtr EnsureZstdSuccess(UIntPtr returnValue) { }

	[Extension]
	public static IntPtr EnsureZstdSuccess(IntPtr returnValue) { }

	private static void ThrowException(UIntPtr returnValue, string message) { }

}

