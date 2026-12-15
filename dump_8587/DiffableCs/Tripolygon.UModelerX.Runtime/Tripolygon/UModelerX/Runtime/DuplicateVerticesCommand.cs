namespace Tripolygon.UModelerX.Runtime;

public class DuplicateVerticesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectVertices>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <DuplicatedVertexIDs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Dictionary<Int32, Int32> <DictFromNewVertexIDToOriginalVertexID>k__BackingField; //Field offset: 0x78

	public private Dictionary<Int32, Int32> DictFromNewVertexIDToOriginalVertexID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Int32> DuplicatedVertexIDs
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

	public DuplicateVerticesCommand() { }

	public DuplicateVerticesCommand(List<Int32> inVertexIDs, bool bInSelectVertices = true) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Dictionary<Int32, Int32> get_DictFromNewVertexIDToOriginalVertexID() { }

	[CompilerGenerated]
	public List<Int32> get_DuplicatedVertexIDs() { }

	[CompilerGenerated]
	public bool get_SelectVertices() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	[CompilerGenerated]
	private void set_DictFromNewVertexIDToOriginalVertexID(Dictionary<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_DuplicatedVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_SelectVertices(bool value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

}

