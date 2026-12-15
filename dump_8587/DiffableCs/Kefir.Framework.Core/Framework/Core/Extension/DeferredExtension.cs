namespace Framework.Core.Extension;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class DeferredExtension
{

	[Extension]
	public static void Left(IDeferred<IEither`2<TLeft, TRight>> deferred, TLeft left) { }

	[Extension]
	public static void Right(IDeferred<IEither`2<TLeft, TRight>> deferred, TRight right) { }

}

