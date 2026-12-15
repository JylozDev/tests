namespace Tripolygon.UModelerX.Runtime;

public class KillVerticesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Int32[] VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KillVerticesCommand() { }

	public KillVerticesCommand(List<Int32> inVertexIDs) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

}

