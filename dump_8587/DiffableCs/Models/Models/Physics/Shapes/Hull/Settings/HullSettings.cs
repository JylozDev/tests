namespace Models.Physics.Shapes.Hull.Settings;

public static class HullSettings
{
	public const int MinVertexCount = 3; //Field offset: 0x0
	public const float FactoryVertexOnLineDistanceEps = 0,0001; //Field offset: 0x0
	public const float FactorySameVertexDistanceSqrEps = 9,999999E-09; //Field offset: 0x0
	public const float FactorySameVertexDistanceEps = 0,0001; //Field offset: 0x0
	public const float QuickHullEdgeConvexityDotEps = 1E-05; //Field offset: 0x0
	public const float QuickHullFaceConvexityDotEps = 1E-05; //Field offset: 0x0
	public const float QuickHullSameNormalDot = 0,999; //Field offset: 0x0
	public const float QuickHullPlaneNormalLengthEps = 0,001; //Field offset: 0x0
	public const float FactoryVertexOnLineDistanceSqrEps = 1E-06; //Field offset: 0x0
	public const float QuickHullVertexOnPlaneDistanceEps = 0,001; //Field offset: 0x0
	public const float QuickHullVertexOnLineDistanceEps = 0,001; //Field offset: 0x0
	public const float QuickHullSameVertexDistanceSqrEps = 0,01; //Field offset: 0x0
	public const float QuickHullSameVertexDistanceEps = 0,1; //Field offset: 0x0
	public const int QuickHullSolveVertexPositionMaxIterationCount = 300; //Field offset: 0x0
	public const int QuickHullSolveCoplanarFacesMaxIterationsCount = 100; //Field offset: 0x0
	public const int MinFaceCount = 2; //Field offset: 0x0
	public const int MinEdgeCount = 6; //Field offset: 0x0
	public const float QuickHullVertexOnLineDistanceSqrEps = 1E-06; //Field offset: 0x0
	public const float FactoryVertexOnPlaneDistanceEps = 0,0001; //Field offset: 0x0

}

