namespace Models.Physics.Shapes.Hull.Factory.Common;

public static class HullFactoryShapeBuilderFromDefData
{
	private static readonly Dictionary<ValueTuple`2<Int32, Int32>, Int32> _edgePointers; //Field offset: 0x0

	private static HullFactoryShapeBuilderFromDefData() { }

	public static void BuildHull(ref HullShapeData hull, in Span<float3>& verticesDefData, in Span<HullFaceDefData>& facesDefData, in Span<Int32>& facesDefVerticesData) { }

}

