namespace Tripolygon.UModelerX.Runtime;

public class DuplicateEdgesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectEdges>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <EdgeIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <DuplicatedEdgeIDs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Dictionary<Int32, Int32> <DictFromNewEdgeIDToOriginalEdgeID>k__BackingField; //Field offset: 0x78

	public private Dictionary<Int32, Int32> DictFromNewEdgeIDToOriginalEdgeID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Int32> DuplicatedEdgeIDs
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

	public DuplicateEdgesCommand() { }

	public DuplicateEdgesCommand(List<Int32> inEdgeIDs, bool bInSelectEdges = true) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Dictionary<Int32, Int32> get_DictFromNewEdgeIDToOriginalEdgeID() { }

	[CompilerGenerated]
	public List<Int32> get_DuplicatedEdgeIDs() { }

	[CompilerGenerated]
	public Int32[] get_EdgeIDs() { }

	[CompilerGenerated]
	public bool get_SelectEdges() { }

	[CompilerGenerated]
	private void set_DictFromNewEdgeIDToOriginalEdgeID(Dictionary<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_DuplicatedEdgeIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_EdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectEdges(bool value) { }

}

