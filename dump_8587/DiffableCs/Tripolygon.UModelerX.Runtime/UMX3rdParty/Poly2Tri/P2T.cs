namespace UMX3rdParty.Poly2Tri;

public static class P2T
{
	private static TriangulationAlgorithm _defaultAlgorithm; //Field offset: 0x0

	public static TriangulationContext CreateContext(TriangulationAlgorithm algorithm) { }

	public static void Triangulate(PolygonSet ps) { }

	public static bool Triangulate(Polygon p) { }

	public static void Triangulate(ConstrainedPointSet cps) { }

	public static void Triangulate(PointSet ps) { }

	public static bool Triangulate(TriangulationAlgorithm algorithm, Triangulatable t) { }

	public static bool Triangulate(TriangulationContext tcx) { }

	public static void Warmup() { }

}

