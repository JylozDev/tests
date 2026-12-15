namespace Models.Utils.Extensions;

[Extension]
public static class PrimitiveModelExtensions
{

	[Extension]
	public static bool IsEmpty(IPrimitiveModel<T> model) { }

	[Extension]
	public static void SwapValue(IPrimitiveModel<T> first, IPrimitiveModel<T> second) { }

	[Extension]
	public static void TrySetValue(IPrimitiveModel<T> model, T value) { }

	[Extension]
	public static void TrySetValue(IPrimitiveModel<T> model, IIdentified value) { }

}

