namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public static class ClipeerIntersect
{
	public static Dictionary<Vector2Long, Int32> intersectVetexIndex; //Field offset: 0x0
	public static Dictionary<Vector2Long, Int32> alreadyVetexIndex; //Field offset: 0x8
	public static Dictionary<Int32, Vector2Long> vetexIndexIntersect; //Field offset: 0x10
	public static int newIndex; //Field offset: 0x18
	public static bool DetectIntersect; //Field offset: 0x1C

	private static ClipeerIntersect() { }

	public static void AddAlreadyVertex(int vertexID, Vector2Long vector2Long) { }

	public static void AddVertex(int vertexID, Vector2Long vector2Long) { }

	public static int GetIndex(Vector2Long vector2Long) { }

	public static void IndexClear() { }

}

