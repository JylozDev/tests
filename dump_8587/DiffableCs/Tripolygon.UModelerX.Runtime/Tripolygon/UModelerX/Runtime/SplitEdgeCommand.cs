namespace Tripolygon.UModelerX.Runtime;

public class SplitEdgeCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	[SerializeField]
	private int <EdgeID>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <NewPos>k__BackingField; //Field offset: 0x6C
	public List<RecreateFaceData> OriginalFaceDatas; //Field offset: 0x78
	public Dictionary<EdUVEdgeKey, Vector2> NewUVs; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <OriginalFaceIDs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <OnlyEdgesVertexIDs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private int <NewVertexID>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <NewUVIDs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <NewFaceIDs>k__BackingField; //Field offset: 0xA8

	public int EdgeID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<Int32> NewFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Vector3 NewPos
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public List<Int32> NewUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private int NewVertexID
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public List<Int32> OnlyEdgesVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> OriginalFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SplitEdgeCommand() { }

	public SplitEdgeCommand(int inEdgeID, Vector3 inNewPos) { }

	[CompilerGenerated]
	private void <InitailizeShelf>b__4_0(ref EdLoopHelper loop, ref List<Int32>& loopIDs) { }

	private void CreateElement() { }

	[CompilerGenerated]
	public int get_EdgeID() { }

	[CompilerGenerated]
	public List<Int32> get_NewFaceIDs() { }

	[CompilerGenerated]
	public Vector3 get_NewPos() { }

	[CompilerGenerated]
	public List<Int32> get_NewUVIDs() { }

	[CompilerGenerated]
	public int get_NewVertexID() { }

	[CompilerGenerated]
	public List<Int32> get_OnlyEdgesVertexIDs() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalFaceIDs() { }

	public int GetNewFaceID(int originalFaceID) { }

	private void InitailizeShelf() { }

	private void KillElement() { }

	[CompilerGenerated]
	public void set_EdgeID(int value) { }

	[CompilerGenerated]
	public void set_NewFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_NewPos(Vector3 value) { }

	[CompilerGenerated]
	public void set_NewUVIDs(List<Int32> value) { }

	[CompilerGenerated]
	private void set_NewVertexID(int value) { }

	[CompilerGenerated]
	public void set_OnlyEdgesVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_OriginalFaceIDs(List<Int32> value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

