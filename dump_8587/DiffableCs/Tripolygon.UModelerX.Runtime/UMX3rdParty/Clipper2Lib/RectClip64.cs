namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class RectClip64
{
	[NullableContext(0)]
	internal enum Location : int
	{
		left = 0,
		top = 1,
		right = 2,
		bottom = 3,
		inside = 4,
	}

	protected readonly Rect64 rect_; //Field offset: 0x10
	protected readonly Point64 mp_; //Field offset: 0x30
	protected readonly Path64 rectPath_; //Field offset: 0x48
	protected Rect64 pathBounds_; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	protected List<OutPt2> results_; //Field offset: 0x70
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	protected List<OutPt2>[] edges_; //Field offset: 0x78
	protected int currIdx_; //Field offset: 0x80

	internal RectClip64(Rect64 rect) { }

	internal OutPt2 Add(Point64 pt, bool startingNewPath = false) { }

	private void AddCorner(ref Location loc, bool isClockwise) { }

	private void AddCorner(Location prev, Location curr) { }

	private static void AddToEdge(List<OutPt2> edge, OutPt2 op) { }

	private static bool AreOpposites(Location prev, Location curr) { }

	private void CheckEdges() { }

	public Paths64 Execute(Paths64 paths) { }

	private void ExecuteInternal(Path64 path) { }

	private static Location GetAdjacentLocation(Location loc, bool isClockwise) { }

	private static uint GetEdgesForPt(Point64 pt, Rect64 rec) { }

	protected static bool GetIntersection(Path64 rectPath, Point64 p, Point64 p2, ref Location loc, out Point64 ip) { }

	protected static bool GetLocation(Rect64 rec, Point64 pt, out Location loc) { }

	protected void GetNextLocation(Path64 path, ref Location loc, ref int i, int highI) { }

	private Path64 GetPath(OutPt2 op) { }

	private static bool GetSegmentIntersection(Point64 p1, Point64 p2, Point64 p3, Point64 p4, out Point64 ip) { }

	private static bool HasHorzOverlap(Point64 left1, Point64 right1, Point64 left2, Point64 right2) { }

	private static bool HasVertOverlap(Point64 top1, Point64 bottom1, Point64 top2, Point64 bottom2) { }

	private static bool HeadingClockwise(Location prev, Location curr) { }

	private static bool IsClockwise(Location prev, Location curr, Point64 prevPt, Point64 currPt, Point64 rectMidPoint) { }

	private static bool IsHeadingClockwise(Point64 pt1, Point64 pt2, int edgeIdx) { }

	private static bool IsHorizontal(Point64 pt1, Point64 pt2) { }

	private static bool Path1ContainsPath2(Path64 path1, Path64 path2) { }

	private static void SetNewOwner(OutPt2 op, int newIdx) { }

	private bool StartLocsAreClockwise(List<Location> startLocs) { }

	private void TidyEdgePair(int idx, List<OutPt2> cw, List<OutPt2> ccw) { }

	private static void UncoupleEdge(OutPt2 op) { }

	private static OutPt2 UnlinkOp(OutPt2 op) { }

	private static OutPt2 UnlinkOpBack(OutPt2 op) { }

}

