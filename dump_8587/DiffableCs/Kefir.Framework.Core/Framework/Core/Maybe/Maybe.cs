namespace Framework.Core.Maybe;

public static class Maybe
{

	[NullableContext(1)]
	public static Maybe<T> Just(T value) { }

}

