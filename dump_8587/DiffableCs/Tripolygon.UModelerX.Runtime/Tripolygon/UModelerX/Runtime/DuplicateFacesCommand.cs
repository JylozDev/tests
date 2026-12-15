namespace Tripolygon.UModelerX.Runtime;

public class DuplicateFacesCommand : UMXCompositeCommand
{
	private Dictionary<Int32, Int32> duplicateVertexIDDictionary; //Field offset: 0x60
	private Dictionary<Int32, Int32> duplicateUVIDDictionary; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectFaces>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <DuplicatedFaceIDs>k__BackingField; //Field offset: 0x80

	public private List<Int32> DuplicatedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool SelectFaces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 627
	}

	public DuplicateFacesCommand() { }

	public DuplicateFacesCommand(List<Int32> inFaceIDs, bool bInSelectFaces = true) { }

	[CompilerGenerated]
	private void <ExecuteCommandsImpl>g__DuplicateUVs|2_1(List<Int32> uvIDs) { }

	[CompilerGenerated]
	private void <ExecuteCommandsImpl>g__DuplicateVertices|2_0(List<Int32> vertexIDs) { }

	private int DuplicateUV(int uvID) { }

	private int DuplicateVertex(int vertexID) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public List<Int32> get_DuplicatedFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public bool get_SelectFaces() { }

	[CompilerGenerated]
	private void set_DuplicatedFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectFaces(bool value) { }

}

