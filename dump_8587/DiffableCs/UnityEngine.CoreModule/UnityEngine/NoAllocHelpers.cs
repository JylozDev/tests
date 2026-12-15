namespace UnityEngine;

[VisibleToOtherModules]
internal static class NoAllocHelpers
{
	private class ListPrivateFieldAccess
	{
		internal T[] _items; //Field offset: 0x0
		internal int _size; //Field offset: 0x0
		internal int _version; //Field offset: 0x0

	}


	public static ReadOnlySpan<T> CreateReadOnlySpan(List<T> list) { }

	public static void EnsureListElemCount(List<T> list, int count) { }

	public static T[] ExtractArrayFromList(List<T> list) { }

	[RequiredByNativeCode]
	private static Array PrepareListForNativeFill(object list, Type elementType, int newSize) { }

	public static void ResetListContents(List<T> list, ReadOnlySpan<T> span) { }

	public static void ResetListSize(List<T> list, int size) { }

	public static int SafeLength(Array values) { }

	public static int SafeLength(List<T> values) { }

}

