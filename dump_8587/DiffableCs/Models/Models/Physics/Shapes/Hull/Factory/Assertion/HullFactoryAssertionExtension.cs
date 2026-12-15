namespace Models.Physics.Shapes.Hull.Factory.Assertion;

public static class HullFactoryAssertionExtension
{
	private static readonly HashSet<ValueTuple`2<Int32, Int32>> _assertEdges; //Field offset: 0x0

	private static HullFactoryAssertionExtension() { }

	[Conditional("DEVELOP")]
	public static void AssertFacesDefData(int vertexCount, in Span<HullFaceDefData>& facesDefData, in Span<Int32>& facesDefVerticesData) { }

	[Conditional("DEVELOP")]
	public static void AssertVerticesDefData(in Span<float3>& verticesDefData) { }

}

