namespace Tripolygon.UModelerX.Runtime;

public class DuplicateFaceSplitByEdgeCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	[SerializeField]
	private int <FaceID>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <Vertex0ID>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[SerializeField]
	private int <Vertex1ID>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <VertexIDs>k__BackingField; //Field offset: 0x78
	public bool IsUnwrapped; //Field offset: 0x80
	public List<Vector3> Face0VertexPoses; //Field offset: 0x88
	public List<Vector2> Face0UVs; //Field offset: 0x90
	private List<Int32> KillEdgeIDs; //Field offset: 0x98
	public int NewFaceID; //Field offset: 0xA0

	public int FaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Vertex0ID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Vertex1ID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<Int32> VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DuplicateFaceSplitByEdgeCommand() { }

	public void Assign(int inFaceID, int inVertex0ID, int inVertex1ID, List<Int32> vertexIDs) { }

	public static bool Check(EdMesh edMesh, int inFaceID, int inVertex0ID, int inVertex1ID, List<Int32> vertexIDs) { }

	private void CreateElement() { }

	[CompilerGenerated]
	public int get_FaceID() { }

	[CompilerGenerated]
	public int get_Vertex0ID() { }

	[CompilerGenerated]
	public int get_Vertex1ID() { }

	[CompilerGenerated]
	public List<Int32> get_VertexIDs() { }

	private void InitailizeShelf() { }

	private void KillElement() { }

	[CompilerGenerated]
	public void set_FaceID(int value) { }

	[CompilerGenerated]
	public void set_Vertex0ID(int value) { }

	[CompilerGenerated]
	public void set_Vertex1ID(int value) { }

	[CompilerGenerated]
	public void set_VertexIDs(List<Int32> value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

