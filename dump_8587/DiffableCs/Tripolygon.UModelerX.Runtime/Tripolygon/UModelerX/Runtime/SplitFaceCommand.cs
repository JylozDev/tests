namespace Tripolygon.UModelerX.Runtime;

public class SplitFaceCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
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
	public List<Int32> Face0VertexIDs; //Field offset: 0x78
	public List<Int32> Face1VertexIDs; //Field offset: 0x80
	public List<Int32> Face0UVIDs; //Field offset: 0x88
	public List<Int32> Face1UVIDs; //Field offset: 0x90
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvChannel", "uvIDs"})]
	public List<ValueTuple`2<Int32, List`1<Int32>>> Face0MultiUVIDs; //Field offset: 0x98
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvChannel", "uvIDs"})]
	public List<ValueTuple`2<Int32, List`1<Int32>>> Face1MultiUVIDs; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <SplitFaces>k__BackingField; //Field offset: 0xA8

	public int FaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private List<Int32> SplitFaces
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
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

	public SplitFaceCommand() { }

	public void Assign(int inFaceID, int inVertex0ID, int inVertex1ID) { }

	public bool Check(EdMesh edMesh, int inFaceID, int inVertex0ID, int inVertex1ID) { }

	private void CreateElement() { }

	[CompilerGenerated]
	public int get_FaceID() { }

	[CompilerGenerated]
	public List<Int32> get_SplitFaces() { }

	[CompilerGenerated]
	public int get_Vertex0ID() { }

	[CompilerGenerated]
	public int get_Vertex1ID() { }

	private void InitailizeShelf() { }

	private void KillElement() { }

	[CompilerGenerated]
	public void set_FaceID(int value) { }

	[CompilerGenerated]
	private void set_SplitFaces(List<Int32> value) { }

	[CompilerGenerated]
	public void set_Vertex0ID(int value) { }

	[CompilerGenerated]
	public void set_Vertex1ID(int value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

