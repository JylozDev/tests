namespace Tripolygon.UModelerX.Runtime;

public class KillVertexCommand : UMXModelerCommandBase
{
	[SerializeReference]
	private List<ICommand> killEdgeCmdList; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <VertexID>k__BackingField; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int VertexID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public KillVertexCommand() { }

	public KillVertexCommand(int inVertexID) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_VertexID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_VertexID(int value) { }

	public virtual bool Verify() { }

}

