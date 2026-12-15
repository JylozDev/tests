namespace Tripolygon.UModelerX.Runtime;

public class MergeVertexCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public HashSet<Int32> killVertexIDs; //Field offset: 0x10
		public MergeVertexCommand <>4__this; //Field offset: 0x18
		public Converter<Int32, Int32> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass16_0() { }

		internal int <CreateElement>b__0(int a) { }

	}

	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertices", "loopIDs", "channelUVIDs", "uvChannel", "uvIDs"})]
	private Dictionary<Int32, ValueTuple`3<List`1<Int32>, List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> <FaceLoopVertexUVIDs>k__BackingField; //Field offset: 0x68
	public HashSet<Int32> KillOnlyEdgesAnotherVertexIDs; //Field offset: 0x70
	public HashSet<Int32> KillEdges; //Field offset: 0x78
	public HashSet<Int32> KillUVs; //Field offset: 0x80
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceID", "channel"})]
	private Dictionary<ValueTuple`2<Int32, Int32>, Int32> FaceChannelToNewUVID; //Field offset: 0x88
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceID", "channel"})]
	private Dictionary<ValueTuple`2<Int32, Int32>, Int32> FaceChannelToKeepUVID; //Field offset: 0x90
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"faceID", "channel"})]
	private Dictionary<ValueTuple`2<Int32, Int32>, HashSet`1<Int32>> FaceChannelToUVIDGroup; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <VertexIDList>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <TargetPosition>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Dictionary<HashSet`1<Int32>, Vector2> <NewUVs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private int <CreatedVertexID>k__BackingField; //Field offset: 0xC0

	public private int CreatedVertexID
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"vertices", "loopIDs", "channelUVIDs", "uvChannel", "uvIDs"})]
	public Dictionary<Int32, ValueTuple`3<List`1<Int32>, List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> FaceLoopVertexUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dictionary<HashSet`1<Int32>, Vector2> NewUVs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Vector3 TargetPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public List<Int32> VertexIDList
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public MergeVertexCommand(List<Int32> inVertexIDList, Vector3 inPosition) { }

	public MergeVertexCommand() { }

	private bool AreLoopsConsecutive(List<Int32> killLoopIDs, List<Int32> allLoopIDs) { }

	private void CreateElement() { }

	[CompilerGenerated]
	public int get_CreatedVertexID() { }

	[CompilerGenerated]
	public Dictionary<Int32, ValueTuple`3<List`1<Int32>, List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> get_FaceLoopVertexUVIDs() { }

	[CompilerGenerated]
	public Dictionary<HashSet`1<Int32>, Vector2> get_NewUVs() { }

	[CompilerGenerated]
	public Vector3 get_TargetPosition() { }

	[CompilerGenerated]
	public List<Int32> get_VertexIDList() { }

	private List<ValueTuple`2<Int32, Int32>> GetKillLoopGroups(List<Int32> killLoopIDs, List<Int32> allLoopIDs) { }

	private int GetNextLoopID(int loopID) { }

	private void InitailizeShelf() { }

	private void KillElement() { }

	[CompilerGenerated]
	private void set_CreatedVertexID(int value) { }

	[CompilerGenerated]
	public void set_FaceLoopVertexUVIDs(Dictionary<Int32, ValueTuple`3<List`1<Int32>, List`1<Int32>, List`1<ValueTuple`2<Int32, List`1<Int32>>>>> value) { }

	[CompilerGenerated]
	public void set_NewUVs(Dictionary<HashSet`1<Int32>, Vector2> value) { }

	[CompilerGenerated]
	public void set_TargetPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_VertexIDList(List<Int32> value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

