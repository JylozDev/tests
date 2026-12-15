namespace Tripolygon.UModelerX.Runtime;

public class LinearArrayEdgesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectEdges>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <EdgeIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ArrayEdgeIDs>k__BackingField; //Field offset: 0x70
	private List<Vector3> offsets; //Field offset: 0x78
	private Dictionary<Int32, Int32> arrayVertexIDDictionary; //Field offset: 0x80

	public private List<Int32> ArrayEdgeIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Int32[] EdgeIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool SelectEdges
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LinearArrayEdgesCommand() { }

	public LinearArrayEdgesCommand(List<Int32> inFaceIDs, List<Vector3> offsets, bool bInSelectEdges = true) { }

	private int ArrayVertex(int vertexID, Vector3 offset) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public List<Int32> get_ArrayEdgeIDs() { }

	[CompilerGenerated]
	public Int32[] get_EdgeIDs() { }

	[CompilerGenerated]
	public bool get_SelectEdges() { }

	[CompilerGenerated]
	private void set_ArrayEdgeIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_EdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectEdges(bool value) { }

}

