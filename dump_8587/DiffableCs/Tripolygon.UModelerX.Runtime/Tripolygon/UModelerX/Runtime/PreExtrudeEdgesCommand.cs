namespace Tripolygon.UModelerX.Runtime;

public class PreExtrudeEdgesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectEdges>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <EdgeIDs>k__BackingField; //Field offset: 0x68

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

	public PreExtrudeEdgesCommand() { }

	public PreExtrudeEdgesCommand(List<Int32> inEdgeIDs, bool bInSelectEdges = true) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Int32[] get_EdgeIDs() { }

	[CompilerGenerated]
	public bool get_SelectEdges() { }

	[CompilerGenerated]
	public void set_EdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectEdges(bool value) { }

}

