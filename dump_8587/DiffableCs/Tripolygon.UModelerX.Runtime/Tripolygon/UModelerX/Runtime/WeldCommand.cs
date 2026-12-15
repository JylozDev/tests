namespace Tripolygon.UModelerX.Runtime;

public class WeldCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public WeldCommand <>4__this; //Field offset: 0x10
		public Dictionary<Int32, Int32> newVertexIDs; //Field offset: 0x18
		public Dictionary<Int32, Int32> newUVIDs; //Field offset: 0x20
		public Func<Int32, Int32> <>9__0; //Field offset: 0x28
		public Func<Int32, Int32> <>9__1; //Field offset: 0x30
		public Func<Int32, Int32> <>9__2; //Field offset: 0x38

		public <>c__DisplayClass6_0() { }

		internal int <CreateElement>b__0(int a) { }

		internal int <CreateElement>b__1(int a) { }

		internal int <CreateElement>b__2(int a) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private float <Distance>k__BackingField; //Field offset: 0x68
	[SerializeField]
	public Int32[] verticesIDs; //Field offset: 0x70
	public Int32[] weldedVerticesIDs; //Field offset: 0x78
	private HashSet<Int32> allRemoveEdgeIDs; //Field offset: 0x80
	private HashSet<Int32> allRemoveUVIDs; //Field offset: 0x88
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertices", "uvs"})]
	private List<ValueTuple`2<List`1<Int32>, List`1<Int32>>> faceVertexUVs; //Field offset: 0x90
	private List<List`1<Int32>> faceHolesVertices; //Field offset: 0x98
	private List<List`1<Int32>> edgesVertices; //Field offset: 0xA0
	private Dictionary<Int32, Int32> VertexGroupID; //Field offset: 0xA8
	private Dictionary<Int32, Int32> UVGroupID; //Field offset: 0xB0
	private Dictionary<Int32, Vector3> VerticesPosition; //Field offset: 0xB8
	private Dictionary<Int32, Vector2> UVs; //Field offset: 0xC0
	private Dictionary<Int32, HashSet`1<Int32>> LinkedUVIDs; //Field offset: 0xC8
	private Dictionary<Int32, Int32> uvVertexID; //Field offset: 0xD0
	public Dictionary<Int32, Vector3> NewVertexPositions; //Field offset: 0xD8
	public Dictionary<Int32, Int32> NewVertexIDs; //Field offset: 0xE0
	public Dictionary<Int32, Vector2> NewUVs; //Field offset: 0xE8

	public float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public WeldCommand() { }

	public void Assign(IEnumerable<Int32> inVertexIDs, float inDistance) { }

	public void Assign(float inDistance) { }

	protected void CreateElement() { }

	[CompilerGenerated]
	public float get_Distance() { }

	private void GetNeighborOffsets(List<Vector3Int> offsets) { }

	[CompilerGenerated]
	public void set_Distance(float value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

	private Vector3Int WorldToCell(Vector3 position) { }

}

