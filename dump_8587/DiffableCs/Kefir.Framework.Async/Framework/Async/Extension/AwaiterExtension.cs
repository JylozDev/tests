namespace Framework.Async.Extension;

[Extension]
public static class AwaiterExtension
{

	[Extension]
	[NullableContext(1)]
	public static IAwaiter<T> ToAsync(T result) { }

}

