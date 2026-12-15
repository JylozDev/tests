namespace UMX3rdParty.Clipper2Lib;

public static class InternalClipper
{
	internal struct MultiplyUInt64Result
	{
		public ulong lo64; //Field offset: 0x0
		public ulong hi64; //Field offset: 0x8

	}

	internal const long MaxInt64 = 9223372036854775807; //Field offset: 0x0
	internal const long MaxCoord = 2305843009213693951; //Field offset: 0x0
	internal const double max_coord = 2,30584300921369E+18; //Field offset: 0x0
	internal const double min_coord = -2,30584300921369E+18; //Field offset: 0x0
	internal const long Invalid64 = 9223372036854775807; //Field offset: 0x0
	internal const double defaultArcTolerance = 0,25; //Field offset: 0x0
	internal const double floatingPointTolerance = 1E-12; //Field offset: 0x0
	internal const double defaultMinimumEdgeLength = 0,1; //Field offset: 0x0
	[Nullable(1)]
	private static readonly string precision_range_error; //Field offset: 0x0

	private static InternalClipper() { }

	internal static long CheckCastInt64(double val) { }

	internal static void CheckPrecision(int precision) { }

	public static double CrossProduct(Point64 pt1, Point64 pt2, Point64 pt3) { }

	internal static double CrossProduct(PointD vec1, PointD vec2) { }

	internal static double DotProduct(Point64 pt1, Point64 pt2, Point64 pt3) { }

	internal static double DotProduct(PointD vec1, PointD vec2) { }

	public static Point64 GetClosestPtOnSegment(Point64 offPt, Point64 seg1, Point64 seg2) { }

	public static bool GetSegmentIntersectPt(Point64 ln1a, Point64 ln1b, Point64 ln2a, Point64 ln2b, out Point64 ip) { }

	internal static bool IsAlmostZero(double value) { }

	internal static bool IsCollinear(Point64 pt1, Point64 sharedPt, Point64 pt2) { }

	public static MultiplyUInt64Result MultiplyUInt64(ulong a, ulong b) { }

	[NullableContext(1)]
	public static PointInPolygonResult PointInPolygon(Point64 pt, Path64 polygon) { }

	internal static bool ProductsAreEqual(long a, long b, long c, long d) { }

	internal static bool SegsIntersect(Point64 seg1a, Point64 seg1b, Point64 seg2a, Point64 seg2b, bool inclusive = false) { }

	internal static int TriSign(long x) { }

}

