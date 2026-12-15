namespace Tripolygon.UModelerX.Runtime;

public static class CollectionCacheManager
{
	private static CollectionCacheContainer<Boolean> boolContainer; //Field offset: 0x0
	private static CollectionCacheContainer<Vector2> vector2Container; //Field offset: 0x8
	private static CollectionCacheContainer<Vector3> vector3Container; //Field offset: 0x10
	private static CollectionCacheContainer<Vector4> vector4Container; //Field offset: 0x18
	private static CollectionCacheContainer<Int32> ElemIDTypeContainer; //Field offset: 0x20
	private static CollectionCacheContainer<Color32> color32Container; //Field offset: 0x28
	private static CollectionCacheContainer<Int32, Int32> ElemIDtoElemIDTypeContainer; //Field offset: 0x30

	private static CollectionCacheManager() { }

	public static void Clear() { }

	public static Boolean[] GetBoolArray(int capacity) { }

	public static Color32[] GetColor32Array(int capacity) { }

	public static List<Color32> GetColor32List() { }

	public static Dictionary<Int32, Int32> GetElemIDtoElemIDTypeContainer() { }

	public static HashSet<Int32> GetElemIDTypeHashSet() { }

	public static List<Int32> GetElemIDTypeList() { }

	public static Int32[] GetIntArray(int capacity) { }

	public static Vector2[] GetVector2Array(int capacity) { }

	public static List<Vector2> GetVector2List() { }

	public static Vector3[] GetVector3Array(int capacity) { }

	public static List<Vector3> GetVector3List() { }

	public static Vector4[] GetVector4Array(int capacity) { }

	public static List<Vector4> GetVector4List() { }

}

