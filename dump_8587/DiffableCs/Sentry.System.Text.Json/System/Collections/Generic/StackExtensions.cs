namespace System.Collections.Generic;

[Extension]
internal static class StackExtensions
{

	[Extension]
	public static bool TryPeek(Stack<T> stack, out T result) { }

	[Extension]
	public static bool TryPop(Stack<T> stack, out T result) { }

}

