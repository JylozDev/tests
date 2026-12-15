namespace Unity.Collections;

[Extension]
[VisibleToOtherModules]
internal static class CollectionExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Func<T, String> serializeElement; //Field offset: 0x0

		public <>c__DisplayClass7_0`1() { }

		internal string <SerializedView>b__0(T t) { }

	}


	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void AddToArray(ref T[] array, T item) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void InsertIntoArray(ref T[] array, int index, T item) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
	internal static void RemoveFromArray(ref T[] array, int index) { }

	[Extension]
	internal static string SerializedView(IEnumerable<T> collection, Func<T, String> serializeElement) { }

}

