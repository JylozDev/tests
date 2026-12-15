namespace System;

[Extension]
internal static class ExceptionPolyfills
{

	[DoesNotReturn]
	private static void ThrowArgumentNullException(string paramName) { }

	public static void ThrowIfNull(object argument, string paramName = null) { }

}

