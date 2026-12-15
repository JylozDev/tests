namespace Tripolygon.UModelerX.Runtime;

public class UVPeltUnwrapper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int32, Vector2>, Int32> <>9__30_1; //Field offset: 0x8
		public static Func<KeyValuePair`2<Int32, Vector2>, Vector2> <>9__30_2; //Field offset: 0x10
		public static Func<KeyValuePair`2<Int32, Vector2>, Int32> <>9__31_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<Int32, Vector2>, Vector2> <>9__31_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int <Execute>b__30_1(KeyValuePair<Int32, Vector2> pair) { }

		internal Vector2 <Execute>b__30_2(KeyValuePair<Int32, Vector2> pair) { }

		internal int <Iterate>b__31_0(KeyValuePair<Int32, Vector2> pair) { }

		internal Vector2 <Iterate>b__31_1(KeyValuePair<Int32, Vector2> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public List<HashSet`1<Int32>> boundaries; //Field offset: 0x10
		public UVPeltUnwrapper <>4__this; //Field offset: 0x18
		public object objLcok; //Field offset: 0x20
		public float maxArea; //Field offset: 0x28
		public Int32[] boundaryGroup; //Field offset: 0x30

		public <>c__DisplayClass33_0() { }

		internal void <GetBoundaryUVs>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal Vector2 <GetBoundaryUVs>b__1(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public UVPeltUnwrapper <>4__this; //Field offset: 0x10
		public ConcurrentDictionary<Int32, Vector2> uvsCopy; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal void <RelaxInnerVertices>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	internal struct Properties
	{
		public int iterations; //Field offset: 0x0
		public float peltStrength; //Field offset: 0x4
		public float maxEdgeLength; //Field offset: 0x8
		public bool applyDistanceWeighting; //Field offset: 0xC
		public bool shouldInitCenter; //Field offset: 0xD
		public float boundarySprings; //Field offset: 0x10
		public bool allowIslandBoundaryMove; //Field offset: 0x14

	}

	[CompilerGenerated]
	private UModelerXEditableMesh <Modeler>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <UVIslandID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <UVChannel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Dictionary<Int32, Vector2> <Result>k__BackingField; //Field offset: 0x30
	private Dictionary<Int32, Vector2> boundaryUVs; //Field offset: 0x38
	private Dictionary<Int32, Vector2> originBoundaryUVs; //Field offset: 0x40
	private Dictionary<ValueTuple`2<Int32, Int32>, Int32> edgeCount; //Field offset: 0x48
	public Vector2 center; //Field offset: 0x50
	private Properties properties; //Field offset: 0x58
	public Vector2[] OriginalUVs; //Field offset: 0x70
	private Dictionary<Int32, Vector2> uvs; //Field offset: 0x78
	private HashSet<Int32> islandEdgeIDs; //Field offset: 0x80

	public UModelerXEditableMesh Modeler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dictionary<Int32, Vector2> Result
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] UVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int UVIslandID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVPeltUnwrapper(int uvIslandID, Properties properties) { }

	[CompilerGenerated]
	private Vector2 <Execute>b__30_0(int x) { }

	private Vector2 CalculateCenter() { }

	public void Execute() { }

	private void FindBoundaryUVs() { }

	[CompilerGenerated]
	public UModelerXEditableMesh get_Modeler() { }

	[CompilerGenerated]
	public Dictionary<Int32, Vector2> get_Result() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

	[CompilerGenerated]
	public int get_UVIslandID() { }

	private int GetBoundaryUVs() { }

	public EdMesh GetEdMesh() { }

	private void InitUVs() { }

	public void Iterate(Properties properties) { }

	private int Orientation(Vector2 p, Vector2 q, Vector2 r) { }

	private void RelaxInnerVertices(ConcurrentDictionary<Int32, Vector2> uvsCopy, int step) { }

	[CompilerGenerated]
	public void set_Modeler(UModelerXEditableMesh value) { }

	[CompilerGenerated]
	public void set_Result(Dictionary<Int32, Vector2> value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVIslandID(int value) { }

	private void UpdateBoundaryUVs() { }

}

