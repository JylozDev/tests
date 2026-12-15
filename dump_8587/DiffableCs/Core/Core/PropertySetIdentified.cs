namespace Core;

public static class PropertySetIdentified
{
	private static readonly MethodInfo _getIdsMethod; //Field offset: 0x0

	private static PropertySetIdentified() { }

	public static String[] GetIDs(Type T) { }

	private static String[] GetIDsGeneric() { }

	public static T Property(IdentifiedProperty<T> identified) { }

}

