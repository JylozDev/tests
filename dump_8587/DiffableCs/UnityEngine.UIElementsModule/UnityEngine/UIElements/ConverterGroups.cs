namespace UnityEngine.UIElements;

public static class ConverterGroups
{
	public struct Unsafe
	{

		public static void LazyRegisterGlobal(Type source, Type destination, Func<Delegate> converterDelegate) { }

	}

	private static readonly ConverterGroup s_GlobalConverters; //Field offset: 0x0
	private static readonly Dictionary<String, ConverterGroup> s_BindingConverterGroups; //Field offset: 0x8

	private static ConverterGroups() { }

	public static bool TryConvert(ref TSource source, out TDestination destination) { }

	public static bool TrySetValueGlobal(ref TContainer container, in PropertyPath path, TValue value, out VisitReturnCode returnCode) { }

}

