namespace UnityEngine.UIElements;

public static class UxmlDescriptionCache
{
	public struct CachedDescription
	{
		public UxmlAttributeNames[] attributeNames; //Field offset: 0x0
		public bool editorOnly; //Field offset: 0x8

	}

	private static readonly Dictionary<Type, CachedDescription> s_NamesPerType; //Field offset: 0x0

	private static UxmlDescriptionCache() { }

	public static void RegisterType(Type type, UxmlAttributeNames[] attributeNames, bool isEditorOnly = false) { }

}

