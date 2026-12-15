namespace Tripolygon.UModelerX.Runtime;

public class TakeOutVertexCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private int <VertexID>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ReviveVertexIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ReviveNewVertexIDs>k__BackingField; //Field offset: 0x70

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public List<Int32> ReviveNewVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Int32> ReviveVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int VertexID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TakeOutVertexCommand() { }

	public TakeOutVertexCommand(int inVertexID) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public List<Int32> get_ReviveNewVertexIDs() { }

	[CompilerGenerated]
	public List<Int32> get_ReviveVertexIDs() { }

	[CompilerGenerated]
	public int get_VertexID() { }

	private void MergeFaceEdges(List<Int32> faceIDs) { }

	private void MergeSingleEdges(int edgeID0, int edgeID1) { }

	[CompilerGenerated]
	public void set_ReviveNewVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_ReviveVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_VertexID(int value) { }

}

