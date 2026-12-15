namespace Tripolygon.UModelerX.Runtime;

public class UVPackCommand : UVPositionCommand
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32[], Boolean> <>9__4_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"group", "meshArea", "islandArea", "index"})]
		public static Comparison<ValueTuple`4<PolygonUVIsland, Single, Single, Int32>> <>9__4_2; //Field offset: 0x10
		public static Func<Vector2[], Single> <>9__5_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float <GetIslandBoundaries>b__5_0(Vector2[] l) { }

		internal bool <OnExecute>b__4_0(Int32[] island) { }

		internal int <OnExecute>b__4_2(ValueTuple<PolygonUVIsland, Single, Single, Int32> a, ValueTuple<PolygonUVIsland, Single, Single, Int32> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public UVPackCommand <>4__this; //Field offset: 0x10
		public Int32[][] packIslandFaceIDs; //Field offset: 0x18
		public Single[] uvAreas; //Field offset: 0x20
		public Single[] meshAreas; //Field offset: 0x28
		public Dictionary<Int32, Vector2> packedUVs; //Field offset: 0x30

		public <>c__DisplayClass4_0() { }

		internal void <OnExecute>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal bool <OnExecute>b__3(int x) { }

		internal Vector2 <OnExecute>b__4(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Int32[][] islandFaceIDs; //Field offset: 0x10
		public EdMesh edMesh; //Field offset: 0x18
		public UVPackCommand <>4__this; //Field offset: 0x20
		public ConcurrentDictionary<Int32, Vector2> originalUVs; //Field offset: 0x28
		public EdUVPool uvPool; //Field offset: 0x30
		public object lockObject; //Field offset: 0x38
		public PolygonUVIsland[] uvGroups; //Field offset: 0x40
		public HashSet<Int32> uvIDs; //Field offset: 0x48

		public <>c__DisplayClass6_0() { }

		internal void <Initialize>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal bool <Initialize>b__1(int x) { }

		internal Vector2 <Initialize>b__2(int x) { }

	}

	[SerializeField]
	public Int32[][] IslandFaceIDs; //Field offset: 0x78
	public Vector2[] PackedUVs; //Field offset: 0x80
	public float Padding; //Field offset: 0x88
	public bool UseHoles; //Field offset: 0x8C

	public UVPackCommand(Int32[][] islandFaceIDs, int uvChannel) { }

	private void ApplyFinalFillingScale(PolygonUVIsland[] islands) { }

	private List<Vector2[]> GetIslandBoundaries(Int32[] faceIDs, int uvChannel) { }

	private void Initialize(Int32[][] islandFaceIDs, PolygonUVIsland[] uvGroups, Single[] islandAreas) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	private bool PlaceAllIslandsInUnitSquare(IEnumerable<PolygonUVIsland> islands, Single[] meshAreas, float step = 0,02, bool useHoles = true) { }

}

