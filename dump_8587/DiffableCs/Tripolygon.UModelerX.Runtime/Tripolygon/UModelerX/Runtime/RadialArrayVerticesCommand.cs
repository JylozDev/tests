namespace Tripolygon.UModelerX.Runtime;

public class RadialArrayVerticesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectVertices>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ArrayVertexIDs>k__BackingField; //Field offset: 0x70
	private bool rotationConstraints; //Field offset: 0x78
	private Vector3 targetCenter; //Field offset: 0x7C
	private Vector3 rotationCenter; //Field offset: 0x88
	private List<Quaternion> rotations; //Field offset: 0x98
	private Dictionary<Int32, Int32> arrayVertexIDDictionary; //Field offset: 0xA0

	public private List<Int32> ArrayVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool SelectVertices
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RadialArrayVerticesCommand() { }

	public RadialArrayVerticesCommand(List<Int32> inVertexIDs, Vector3 targetCenter, Vector3 rotationCenter, List<Quaternion> rotations, bool rotationConstraints, bool bInSelectVertices = true) { }

	private int ArrayVertex(int vertexID, Quaternion rotation) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public List<Int32> get_ArrayVertexIDs() { }

	[CompilerGenerated]
	public bool get_SelectVertices() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	[CompilerGenerated]
	private void set_ArrayVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_SelectVertices(bool value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

}

