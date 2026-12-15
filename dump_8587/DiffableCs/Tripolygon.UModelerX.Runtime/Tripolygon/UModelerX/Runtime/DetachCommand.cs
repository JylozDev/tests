namespace Tripolygon.UModelerX.Runtime;

public class DetachCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertexIDs", "multiUVs", "uvChannel", "uvIDs"})]
	private Dictionary<Int32, ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> <FaceLoopVertexUVIDs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertexIDs", "multiUVs", "uvChannel", "uvIDs"})]
	private Dictionary<Int32, List`1<ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>>> <FaceHoleLoopVertexIDs>k__BackingField; //Field offset: 0x78
	public Dictionary<Int32, Int32> VertexRemakeMatch; //Field offset: 0x80
	public Dictionary<Int32, Vector3> VertexPositions; //Field offset: 0x88
	public Dictionary<Int32, Color> VertexColors; //Field offset: 0x90
	public Dictionary<Int32, BoneWeight> VertexBoneWeights; //Field offset: 0x98
	public Dictionary<Int32, Int32> UVRemakeMatch; //Field offset: 0xA0
	public Dictionary<Int32, Int32> UVsVertexIDs; //Field offset: 0xA8
	public Dictionary<Int32, Vector2> UVCoords; //Field offset: 0xB0
	public HashSet<Int32> AllOriginalEdges; //Field offset: 0xB8
	public HashSet<Int32> AllOriginalVertices; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <DetachedFaceIDs>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <DetachedFaceHoleIDs>k__BackingField; //Field offset: 0xD0

	public List<Int32> DetachedFaceHoleIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> DetachedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertexIDs", "multiUVs", "uvChannel", "uvIDs"})]
	public Dictionary<Int32, List`1<ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>>> FaceHoleLoopVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertexIDs", "multiUVs", "uvChannel", "uvIDs"})]
	public Dictionary<Int32, ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> FaceLoopVertexUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DetachCommand() { }

	public void Assign(IEnumerable<Int32> inFaceIDs) { }

	protected override void CreateElement() { }

	[CompilerGenerated]
	public List<Int32> get_DetachedFaceHoleIDs() { }

	[CompilerGenerated]
	public List<Int32> get_DetachedFaceIDs() { }

	[CompilerGenerated]
	public Dictionary<Int32, List`1<ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>>> get_FaceHoleLoopVertexIDs() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Dictionary<Int32, ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> get_FaceLoopVertexUVIDs() { }

	protected override void InitailizeShelf() { }

	protected override void KillElement() { }

	protected override void ModifyElement() { }

	[CompilerGenerated]
	public void set_DetachedFaceHoleIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_DetachedFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceHoleLoopVertexIDs(Dictionary<Int32, List`1<ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>>> value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_FaceLoopVertexUVIDs(Dictionary<Int32, ValueTuple`2<List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

