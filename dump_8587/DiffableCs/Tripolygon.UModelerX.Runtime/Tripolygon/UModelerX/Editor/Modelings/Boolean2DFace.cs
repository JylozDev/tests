namespace Tripolygon.UModelerX.Editor.Modelings;

public class Boolean2DFace
{
	public HashSet<Int32> CollectVertices; //Field offset: 0x10
	public HashSet<Int32> CollectEdges; //Field offset: 0x18
	public HashSet<Int32> CollectLoops; //Field offset: 0x20
	public int faceID; //Field offset: 0x28
	public List<Int32> FaceHoleIDs; //Field offset: 0x30
	public AABB2D aabb; //Field offset: 0x38
	private Paths64 clipperPaths; //Field offset: 0x60

	public Paths64 ClipperPaths
	{
		 get { } //Length: 5
	}

	public Boolean2DFace(EdMesh edMesh, Boolean2DData boolean2DData, int faceID) { }

	public Paths64 get_ClipperPaths() { }

	public List<Paths64> Intersect2D(List<Boolean2DFace> colliderFaces, out List<Int32>& intersectFaces) { }

	public List<Paths64> Intersect2D(Boolean2DEdges colliderEdges) { }

	public bool IsIntersect(AABB2D aabb) { }

	public bool IsIntersect2D(Point64 point) { }

	public bool IsIntersect2D(Boolean2DFace colliderFace) { }

}

