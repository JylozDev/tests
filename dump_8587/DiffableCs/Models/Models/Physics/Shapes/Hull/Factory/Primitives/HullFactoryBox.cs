namespace Models.Physics.Shapes.Hull.Factory.Primitives;

public static class HullFactoryBox
{
	private static readonly float3[] _referenceVertices; //Field offset: 0x0
	private static readonly HullHalfEdgeData[] _referenceEdges; //Field offset: 0x8
	private static readonly HullFaceData[] _referenceFaces; //Field offset: 0x10
	private static readonly PlaneData[] _referencePlanes; //Field offset: 0x18

	private static HullFactoryBox() { }

	[Conditional("DEVELOP")]
	private static void AssertBoxParams(float width, float height, float length) { }

	public static void BuildBoxHull(ref HullShapeData hull, float width, float height, float length) { }

}

