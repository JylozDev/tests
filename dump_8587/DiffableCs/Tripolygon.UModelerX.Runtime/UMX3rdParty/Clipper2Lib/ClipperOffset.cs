namespace UMX3rdParty.Clipper2Lib;

public class ClipperOffset
{
	internal sealed class DeltaCallback64 : MulticastDelegate
	{

		public DeltaCallback64(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Path64 path, PathD path_norms, int currPt, int prevPt, AsyncCallback callback, object object) { }

		public override double EndInvoke(IAsyncResult result) { }

		public override double Invoke(Path64 path, PathD path_norms, int currPt, int prevPt) { }

	}

	private class Group
	{
		internal Paths64 inPaths; //Field offset: 0x10
		internal JoinType joinType; //Field offset: 0x18
		internal EndType endType; //Field offset: 0x1C
		internal bool pathsReversed; //Field offset: 0x20
		internal int lowestPathIdx; //Field offset: 0x24

		public Group(Paths64 paths, JoinType joinType, EndType endType = 0) { }

	}

	private static readonly double Tolerance; //Field offset: 0x0
	private readonly List<Group> _groupList; //Field offset: 0x10
	private Path64 pathOut; //Field offset: 0x18
	private readonly PathD _normals; //Field offset: 0x20
	private Paths64 _solution; //Field offset: 0x28
	private PolyTree64 _solutionTree; //Field offset: 0x30
	private double _groupDelta; //Field offset: 0x38
	private double _delta; //Field offset: 0x40
	private double _mitLimSqr; //Field offset: 0x48
	private double _stepsPerRad; //Field offset: 0x50
	private double _stepSin; //Field offset: 0x58
	private double _stepCos; //Field offset: 0x60
	private JoinType _joinType; //Field offset: 0x68
	private EndType _endType; //Field offset: 0x6C
	[CompilerGenerated]
	private double <ArcTolerance>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <MergeGroups>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private double <MiterLimit>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <PreserveCollinear>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private bool <ReverseSolution>k__BackingField; //Field offset: 0x89
	[CompilerGenerated]
	private DeltaCallback64 <DeltaCallback>k__BackingField; //Field offset: 0x90

	public double ArcTolerance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public DeltaCallback64 DeltaCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool MergeGroups
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public double MiterLimit
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public bool PreserveCollinear
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool ReverseSolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private static ClipperOffset() { }

	public ClipperOffset(double miterLimit = 2, double arcTolerance = 0, bool preserveCollinear = false, bool reverseSolution = false) { }

	public void AddPath(Path64 path, JoinType joinType, EndType endType) { }

	public void AddPaths(Paths64 paths, JoinType joinType, EndType endType) { }

	private static bool AlmostZero(double value, double epsilon = 0,001) { }

	private void BuildNormals(Path64 path) { }

	private int CalcSolutionCapacity() { }

	internal bool CheckPathsReversed() { }

	public void Clear() { }

	private void DoBevel(Path64 path, int j, int k) { }

	private void DoGroupOffset(Group group) { }

	private void DoMiter(Path64 path, int j, int k, double cosA) { }

	private void DoRound(Path64 path, int j, int k, double angle) { }

	private void DoSquare(Path64 path, int j, int k) { }

	public void Execute(double delta, PolyTree64 solutionTree) { }

	public void Execute(double delta, Paths64 solution) { }

	public void Execute(DeltaCallback64 deltaCallback, Paths64 solution) { }

	private void ExecuteInternal(double delta) { }

	[CompilerGenerated]
	public double get_ArcTolerance() { }

	[CompilerGenerated]
	public DeltaCallback64 get_DeltaCallback() { }

	[CompilerGenerated]
	public bool get_MergeGroups() { }

	[CompilerGenerated]
	public double get_MiterLimit() { }

	[CompilerGenerated]
	public bool get_PreserveCollinear() { }

	[CompilerGenerated]
	public bool get_ReverseSolution() { }

	private static PointD GetAvgUnitVector(PointD vec1, PointD vec2) { }

	internal static int GetLowestPathIdx(Paths64 paths) { }

	private Point64 GetPerpendic(Point64 pt, PointD norm) { }

	private PointD GetPerpendicD(Point64 pt, PointD norm) { }

	internal static PointD GetUnitNormal(Point64 pt1, Point64 pt2) { }

	private static double Hypotenuse(double x, double y) { }

	private static PointD IntersectPoint(PointD pt1a, PointD pt1b, PointD pt2a, PointD pt2b) { }

	private static PointD NormalizeVector(PointD vec) { }

	private void OffsetOpenJoined(Group group, Path64 path) { }

	private void OffsetOpenPath(Group group, Path64 path) { }

	private void OffsetPoint(Group group, Path64 path, int j, ref int k) { }

	private void OffsetPolygon(Group group, Path64 path) { }

	private static PointD ReflectPoint(PointD pt, PointD pivot) { }

	[CompilerGenerated]
	public void set_ArcTolerance(double value) { }

	[CompilerGenerated]
	public void set_DeltaCallback(DeltaCallback64 value) { }

	[CompilerGenerated]
	public void set_MergeGroups(bool value) { }

	[CompilerGenerated]
	public void set_MiterLimit(double value) { }

	[CompilerGenerated]
	public void set_PreserveCollinear(bool value) { }

	[CompilerGenerated]
	public void set_ReverseSolution(bool value) { }

	private static PointD TranslatePoint(PointD pt, double dx, double dy) { }

}

