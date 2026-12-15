namespace System.Collections;

internal static class ThrowHelper
{

	[DoesNotReturn]
	internal static void ThrowConcurrentOperation() { }

	[DoesNotReturn]
	internal static void ThrowDuplicateKey(TKey key) { }

	public static void ThrowIfNegative(int value, string paramName = null) { }

	[DoesNotReturn]
	internal static void ThrowIndexArgumentOutOfRange() { }

	[DoesNotReturn]
	internal static void ThrowKeyNotFound(TKey key) { }

	[DoesNotReturn]
	private static void ThrowNegative(int value, string paramName) { }

	[DoesNotReturn]
	internal static void ThrowVersionCheckFailed() { }

}

