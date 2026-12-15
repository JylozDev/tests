namespace Models.Physics.Shapes.Data.Hull;

[Extension]
public static class HullHalfEdgeDataBinarySerializer
{

	[Extension]
	public static bool TryReadHullHalfEdgeData(IBinaryReadStream stream0, out HullHalfEdgeData value0) { }

	[Extension]
	public static void WriteHullHalfEdgeData(IBinaryWriteStream stream0, HullHalfEdgeData value) { }

}

