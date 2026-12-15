namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(1)]
public class ClipperBase
{
	[NullableContext(0)]
	private struct IntersectListSort : IComparer<IntersectNode>
	{

		[IsReadOnly]
		public override int Compare(IntersectNode a, IntersectNode b) { }

	}

	private ClipType _cliptype; //Field offset: 0x10
	private FillRule _fillrule; //Field offset: 0x14
	[Nullable(2)]
	private Active _actives; //Field offset: 0x18
	[Nullable(2)]
	private Active _sel; //Field offset: 0x20
	private readonly List<LocalMinima> _minimaList; //Field offset: 0x28
	private readonly List<IntersectNode> _intersectList; //Field offset: 0x30
	private readonly List<Vertex> _vertexList; //Field offset: 0x38
	private readonly List<OutRec> _outrecList; //Field offset: 0x40
	private readonly List<Int64> _scanlineList; //Field offset: 0x48
	private readonly List<HorzSegment> _horzSegList; //Field offset: 0x50
	private readonly List<HorzJoin> _horzJoinList; //Field offset: 0x58
	private int _currentLocMin; //Field offset: 0x60
	private long _currentBotY; //Field offset: 0x68
	private bool _isSortedMinimaList; //Field offset: 0x70
	private bool _hasOpenPaths; //Field offset: 0x71
	internal bool _using_polytree; //Field offset: 0x72
	internal bool _succeeded; //Field offset: 0x73
	[CompilerGenerated]
	private bool <PreserveCollinear>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private bool <ReverseSolution>k__BackingField; //Field offset: 0x75

	public bool PreserveCollinear
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool ReverseSolution
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ClipperBase() { }

	public void AddClip(Path64 path) { }

	private OutPt AddLocalMaxPoly(Active ae1, Active ae2, Point64 pt) { }

	private OutPt AddLocalMinPoly(Active ae1, Active ae2, Point64 pt, bool isNew = false) { }

	private void AddNewIntersectNode(Active ae1, Active ae2, long topY) { }

	public void AddOpenSubject(Path64 path) { }

	private static OutPt AddOutPt(Active ae, Point64 pt) { }

	protected void AddPath(Path64 path, PathType polytype, bool isOpen = false) { }

	protected void AddPaths(Paths64 paths, PathType polytype, bool isOpen = false) { }

	protected void AddReuseableData(ReuseableDataContainer64 reuseableData) { }

	public void AddSubject(Path64 path) { }

	private void AddToHorzSegList(OutPt op) { }

	private void AdjustCurrXAndCopyToSEL(long topY) { }

	private static double Area(OutPt op) { }

	private static double AreaTriangle(Point64 pt1, Point64 pt2, Point64 pt3) { }

	private bool BuildIntersectList(long topY) { }

	internal static bool BuildPath(OutPt op, bool reverse, bool isOpen, Path64 path) { }

	protected bool BuildPaths(Paths64 solutionClosed, Paths64 solutionOpen) { }

	protected void BuildTree(PolyPathBase polytree, Paths64 solutionOpen) { }

	private bool CheckBounds(OutRec outrec) { }

	private void CheckJoinLeft(Active e, Point64 pt, bool checkCurrX = false) { }

	private void CheckJoinRight(Active e, Point64 pt, bool checkCurrX = false) { }

	private bool CheckSplitOwner(OutRec outrec, List<Int32> splits) { }

	[NullableContext(2)]
	private void CleanCollinear(OutRec outrec) { }

	public void Clear() { }

	protected void ClearSolutionOnly() { }

	private void ConvertHorzSegsToJoins() { }

	private void DeleteFromAEL(Active ae) { }

	private void DisposeIntersectNodes() { }

	private static OutPt DisposeOutPt(OutPt op) { }

	private void DoHorizontal(Active horz) { }

	private void DoIntersections(long topY) { }

	private Active DoMaxima(Active ae) { }

	private void DoSplitOp(OutRec outrec, OutPt splitOp) { }

	private void DoTopOfScanbeam(long y) { }

	private static OutPt DuplicateOp(OutPt op, bool insert_after) { }

	private static bool EdgesAdjacentInAEL(IntersectNode inode) { }

	protected void ExecuteInternal(ClipType ct, FillRule fillRule) { }

	private static Active ExtractFromSEL(Active ae) { }

	private static Active FindEdgeWithMatchingLocMin(Active e) { }

	private static void FixOutRecPts(OutRec outrec) { }

	private void FixSelfIntersects(OutRec outrec) { }

	[CompilerGenerated]
	public bool get_PreserveCollinear() { }

	[CompilerGenerated]
	public bool get_ReverseSolution() { }

	private static Rect64 GetBounds(Path64 path) { }

	public Rect64 GetBounds() { }

	private static Path64 GetCleanPath(OutPt op) { }

	private static Vertex GetCurrYMaximaVertex(Active ae) { }

	private static Vertex GetCurrYMaximaVertex_Open(Active ae) { }

	private static double GetDx(Point64 pt1, Point64 pt2) { }

	private OutPt GetLastOp(Active hotEdge) { }

	private static Active GetMaximaPair(Active ae) { }

	private static PathType GetPolyType(Active ae) { }

	private static Active GetPrevHotEdge(Active ae) { }

	[NullableContext(2)]
	private static OutRec GetRealOutRec(OutRec outRec) { }

	private bool HasLocMinAtY(long y) { }

	[NullableContext(2)]
	private int HorzSegSort(HorzSegment hs1, HorzSegment hs2) { }

	private static void Insert1Before2InSEL(Active ae1, Active ae2) { }

	private void InsertLeftEdge(Active ae) { }

	private void InsertLocalMinimaIntoAEL(long botY) { }

	private static void InsertRightEdge(Active ae, Active ae2) { }

	private void InsertScanline(long y) { }

	private void IntersectEdges(Active ae1, Active ae2, Point64 pt) { }

	private bool IsContributingClosed(Active ae) { }

	private bool IsContributingOpen(Active ae) { }

	private static bool IsFront(Active ae) { }

	private static bool IsHeadingLeftHorz(Active ae) { }

	private static bool IsHeadingRightHorz(Active ae) { }

	private static bool IsHorizontal(Active ae) { }

	private static bool IsHotEdge(Active ae) { }

	private static bool IsJoined(Active e) { }

	private static bool IsMaxima(Active ae) { }

	private static bool IsMaxima(Vertex vertex) { }

	private static bool IsOdd(int val) { }

	private static bool IsOpen(Active ae) { }

	private static bool IsOpenEnd(Vertex v) { }

	private static bool IsOpenEnd(Active ae) { }

	private static bool IsSamePolyType(Active ae1, Active ae2) { }

	private static bool IsValidAelOrder(Active resident, Active newcomer) { }

	[NullableContext(2)]
	private static bool IsValidClosedPath(OutPt op) { }

	[NullableContext(2)]
	private static bool IsValidOwner(OutRec outRec, OutRec testOwner) { }

	private static bool IsVerySmallTriangle(OutPt op) { }

	private static void JoinOutrecPaths(Active ae1, Active ae2) { }

	private void MoveSplits(OutRec fromOr, OutRec toOr) { }

	private OutRec NewOutRec() { }

	private static Vertex NextVertex(Active ae) { }

	private static bool OutrecIsAscending(Active hotEdge) { }

	private static bool Path1InsidePath2(OutPt op1, OutPt op2) { }

	private static PointInPolygonResult PointInOpPolygon(Point64 pt, OutPt op) { }

	[NullableContext(2)]
	private bool PopHorz(out Active ae) { }

	private LocalMinima PopLocalMinima() { }

	private bool PopScanline(out long y) { }

	private static Vertex PrevPrevVertex(Active ae) { }

	private void ProcessHorzJoins() { }

	private void ProcessIntersectList() { }

	private static bool PtsReallyClose(Point64 pt1, Point64 pt2) { }

	private void PushHorz(Active ae) { }

	private void RecursiveCheckOwners(OutRec outrec, PolyPathBase polypath) { }

	protected void Reset() { }

	private static bool ResetHorzDirection(Active horz, Vertex vertexMax, out long leftX, out long rightX) { }

	[CompilerGenerated]
	public void set_PreserveCollinear(bool value) { }

	[CompilerGenerated]
	public void set_ReverseSolution(bool value) { }

	private static void SetDx(Active ae) { }

	private static bool SetHorzSegHeadingForward(HorzSegment hs, OutPt opP, OutPt opN) { }

	private static void SetOwner(OutRec outrec, OutRec newOwner) { }

	private static void SetSides(OutRec outrec, Active startEdge, Active endEdge) { }

	private void SetWindCountForClosedPathEdge(Active ae) { }

	private void SetWindCountForOpenPathEdge(Active ae) { }

	private void Split(Active e, Point64 currPt) { }

	private OutPt StartOpenPath(Active ae, Point64 pt) { }

	private static void SwapActives(ref Active ae1, ref Active ae2) { }

	private static void SwapFrontBackSides(OutRec outrec) { }

	private static void SwapOutrecs(Active ae1, Active ae2) { }

	private void SwapPositionsInAEL(Active ae1, Active ae2) { }

	private static long TopX(Active ae, long currentY) { }

	private static void TrimHorz(Active horzEdge, bool preserveCollinear) { }

	private static void UncoupleOutRec(Active ae) { }

	private void UpdateEdgeIntoAEL(Active ae) { }

	private static bool UpdateHorzSegment(HorzSegment hs) { }

}

