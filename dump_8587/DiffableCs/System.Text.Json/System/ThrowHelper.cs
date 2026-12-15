namespace System;

internal static class ThrowHelper
{

	private static string GetArgumentName(ExceptionArgument argument) { }

	[DoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

}

