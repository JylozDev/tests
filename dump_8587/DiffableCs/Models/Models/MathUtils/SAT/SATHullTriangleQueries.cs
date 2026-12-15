namespace Models.MathUtils.SAT;

public static class SATHullTriangleQueries
{

	public static bool EdgeQuery(in HullShapeData hull, in Span<float3>& triangleInHullSpace, in PlaneData trianglePlaneInHullSpace, in Span<Boolean>& triangleEdgeConvexity, out HullSATEdgeQueryResultData result) { }

	public static bool FaceQueryByHull(in HullShapeData hull, in Span<float3>& triangleInHullSpace, out HullSATFaceQueryResultData result) { }

	public static bool FaceQueryByTriangle(in HullShapeData hull, in Span<float3>& triangleInHullSpace, in PlaneData trianglePlaneInHullSpace, out HullSATFaceQueryResultData result) { }

}

