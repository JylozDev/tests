namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public static class Clipper
{
	private static Rect64 invalidRect64; //Field offset: 0x0
	private static RectD invalidRectD; //Field offset: 0x20

	public static Rect64 InvalidRect64
	{
		 get { } //Length: 98
	}

	public static RectD InvalidRectD
	{
		 get { } //Length: 99
	}

	private static Clipper() { }

	private static void AddPolyNodeToPaths(PolyPath64 polyPath, Paths64 paths) { }

	public static void AddPolyNodeToPathsD(PolyPathD polyPath, PathsD paths) { }

	public static double Area(PathsD paths) { }

	public static double Area(PathD path) { }

	public static double Area(Paths64 paths) { }

	public static double Area(Path64 path) { }

	[NullableContext(2)]
	public static Paths64 BooleanOp(ClipType clipType, Paths64 subject, Paths64 clip, FillRule fillRule) { }

	[NullableContext(2)]
	public static void BooleanOp(ClipType clipType, Paths64 subject, Paths64 clip, PolyTree64 polytree, FillRule fillRule) { }

	public static PathsD BooleanOp(ClipType clipType, PathsD subject, PathsD clip, FillRule fillRule, int precision = 2) { }

	[NullableContext(2)]
	public static void BooleanOp(ClipType clipType, PathsD subject, PathsD clip, PolyTreeD polytree, FillRule fillRule, int precision = 2) { }

	public static Paths64 Difference(Paths64 subject, Paths64 clip, FillRule fillRule) { }

	public static PathsD Difference(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2) { }

	public static double DistanceSqr(Point64 pt1, Point64 pt2) { }

	public static PathD Ellipse(PointD center, double radiusX, double radiusY = 0, int steps = 0) { }

	public static Path64 Ellipse(Point64 center, double radiusX, double radiusY = 0, int steps = 0) { }

	public static Rect64 get_InvalidRect64() { }

	public static RectD get_InvalidRectD() { }

	public static Rect64 GetBounds(Path64 path) { }

	public static Rect64 GetBounds(Paths64 paths) { }

	public static RectD GetBounds(PathD path) { }

	public static RectD GetBounds(PathsD paths) { }

	private static int GetNext(int current, int high, ref Boolean[] flags) { }

	private static int GetPrior(int current, int high, ref Boolean[] flags) { }

	public static PathsD InflatePaths(PathsD paths, double delta, JoinType joinType, EndType endType, double miterLimit = 2, int precision = 2) { }

	public static Paths64 InflatePaths(Paths64 paths, double delta, JoinType joinType, EndType endType, double miterLimit = 2) { }

	public static void InflateRect(ref RectD rec, double dx, double dy) { }

	public static void InflateRect(ref Rect64 rec, int dx, int dy) { }

	public static Paths64 Intersect(Paths64 subject, Paths64 clip, FillRule fillRule) { }

	public static PathsD Intersect(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2) { }

	public static bool IsPositive(PathD poly) { }

	public static bool IsPositive(Path64 poly) { }

	public static Path64 MakePath(Int32[] arr) { }

	public static Path64 MakePath(Int64[] arr) { }

	public static PathD MakePath(Double[] arr) { }

	public static Point64 MidPoint(Point64 pt1, Point64 pt2) { }

	public static PointD MidPoint(PointD pt1, PointD pt2) { }

	public static PathsD MinkowskiDiff(PathD pattern, PathD path, bool isClosed) { }

	public static Paths64 MinkowskiDiff(Path64 pattern, Path64 path, bool isClosed) { }

	public static PathsD MinkowskiSum(PathD pattern, PathD path, bool isClosed) { }

	public static Paths64 MinkowskiSum(Path64 pattern, Path64 path, bool isClosed) { }

	public static Path64 OffsetPath(Path64 path, long dx, long dy) { }

	public static Path64 Path64(PathD path) { }

	public static string Path64ToString(Path64 path) { }

	public static PathD PathD(Path64 path) { }

	public static string PathDToString(PathD path) { }

	public static Paths64 Paths64(PathsD paths) { }

	public static string Paths64ToString(Paths64 paths) { }

	public static PathsD PathsD(Paths64 paths) { }

	public static string PathsDToString(PathsD paths) { }

	public static double PerpendicDistFromLineSqrd(PointD pt, PointD line1, PointD line2) { }

	public static double PerpendicDistFromLineSqrd(Point64 pt, Point64 line1, Point64 line2) { }

	public static PointInPolygonResult PointInPolygon(PointD pt, PathD polygon, int precision = 2) { }

	public static PointInPolygonResult PointInPolygon(Point64 pt, Path64 polygon) { }

	public static bool PointsNearEqual(PointD pt1, PointD pt2, double distanceSqrd) { }

	public static Paths64 PolyTreeToPaths64(PolyTree64 polyTree) { }

	public static PathsD PolyTreeToPathsD(PolyTreeD polyTree) { }

	public static Path64 RamerDouglasPeucker(Path64 path, double epsilon) { }

	public static Paths64 RamerDouglasPeucker(Paths64 paths, double epsilon) { }

	public static PathD RamerDouglasPeucker(PathD path, double epsilon) { }

	public static PathsD RamerDouglasPeucker(PathsD paths, double epsilon) { }

	internal static void RDP(Path64 path, int begin, int end, double epsSqrd, List<Boolean> flags) { }

	internal static void RDP(PathD path, int begin, int end, double epsSqrd, List<Boolean> flags) { }

	public static PathsD RectClip(RectD rect, PathD path, int precision = 2) { }

	public static PathsD RectClip(RectD rect, PathsD paths, int precision = 2) { }

	public static Paths64 RectClip(Rect64 rect, Path64 path) { }

	public static Paths64 RectClip(Rect64 rect, Paths64 paths) { }

	public static Paths64 RectClipLines(Rect64 rect, Path64 path) { }

	public static PathsD RectClipLines(RectD rect, PathsD paths, int precision = 2) { }

	public static PathsD RectClipLines(RectD rect, PathD path, int precision = 2) { }

	public static Paths64 RectClipLines(Rect64 rect, Paths64 paths) { }

	public static PathD ReversePath(PathD path) { }

	public static Path64 ReversePath(Path64 path) { }

	public static Paths64 ReversePaths(Paths64 paths) { }

	public static PathsD ReversePaths(PathsD paths) { }

	public static Path64 ScalePath(Path64 path, double scale) { }

	public static PathD ScalePath(PathD path, double scale) { }

	public static Path64 ScalePath64(PathD path, double scale) { }

	public static PathD ScalePathD(Path64 path, double scale) { }

	public static PathsD ScalePaths(PathsD paths, double scale) { }

	public static Paths64 ScalePaths(Paths64 paths, double scale) { }

	public static Paths64 ScalePaths64(PathsD paths, double scale) { }

	public static PathsD ScalePathsD(Paths64 paths, double scale) { }

	public static Point64 ScalePoint64(Point64 pt, double scale) { }

	public static PointD ScalePointD(Point64 pt, double scale) { }

	public static Rect64 ScaleRect(RectD rec, double scale) { }

	private static void ShowPolyPathStructure(PolyPathD pp, int level) { }

	private static void ShowPolyPathStructure(PolyPath64 pp, int level) { }

	public static void ShowPolyTreeStructure(PolyTree64 polytree) { }

	public static void ShowPolyTreeStructure(PolyTreeD polytree) { }

	public static Path64 SimplifyPath(Path64 path, double epsilon, bool isClosedPath = true) { }

	public static PathD SimplifyPath(PathD path, double epsilon, bool isClosedPath = true) { }

	public static PathsD SimplifyPaths(PathsD paths, double epsilon, bool isClosedPath = true) { }

	public static Paths64 SimplifyPaths(Paths64 paths, double epsilon, bool isClosedPaths = true) { }

	public static double Sqr(long val) { }

	public static double Sqr(double val) { }

	public static Path64 StripDuplicates(Path64 path, bool isClosedPath) { }

	public static PathD StripNearDuplicates(PathD path, double minEdgeLenSqrd, bool isClosedPath) { }

	public static PathD TranslatePath(PathD path, double dx, double dy) { }

	public static Path64 TranslatePath(Path64 path, long dx, long dy) { }

	public static PathsD TranslatePaths(PathsD paths, double dx, double dy) { }

	public static Paths64 TranslatePaths(Paths64 paths, long dx, long dy) { }

	public static Path64 TrimCollinear(Path64 path, bool isOpen = false) { }

	public static PathD TrimCollinear(PathD path, int precision, bool isOpen = false) { }

	public static PathsD Union(PathsD subject, FillRule fillRule) { }

	public static PathsD Union(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2) { }

	public static Paths64 Union(Paths64 subject, Paths64 clip, FillRule fillRule) { }

	public static Paths64 Union(Paths64 subject, FillRule fillRule) { }

	public static Paths64 Xor(Paths64 subject, Paths64 clip, FillRule fillRule) { }

	public static PathsD Xor(PathsD subject, PathsD clip, FillRule fillRule, int precision = 2) { }

}

