namespace Tripolygon.UModelerX.Runtime;

public class RadialArrayEdgesCommand : UMXCompositeCommand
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
	private bool rotationConstraints; //Field offset: 0x78
	private Vector3 targetCenter; //Field offset: 0x7C
	private Vector3 rotationCenter; //Field offset: 0x88
	private List<Quaternion> rotations; //Field offset: 0x98
	private Dictionary<Int32, Int32> arrayVertexIDDictionary; //Field offset: 0xA0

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

	public RadialArrayEdgesCommand() { }

	public RadialArrayEdgesCommand(List<Int32> inEdgeIDs, Vector3 targetCenter, Vector3 rotationCenter, List<Quaternion> rotations, bool rotationConstraints, bool bInSelectEdges = true) { }

	private int ArrayVertex(int vertexID, Quaternion rotation) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public List<Int32> get_ArrayEdgeIDs() { }

	[CompilerGenerated]
	public Int32[] get_EdgeIDs() { }

	[CompilerGenerated]
	public bool get_SelectEdges() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_ArrayEdgeIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_EdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectEdges(bool value) { }

}

