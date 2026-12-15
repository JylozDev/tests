namespace Tripolygon.UModelerX.Runtime;

public class KillEdgeCommand : UMXModelerCommandBase
{
	[SerializeReference]
	private List<ICommand> killFaceCmdList; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <EdgeID>k__BackingField; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int EdgeID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public KillEdgeCommand() { }

	public KillEdgeCommand(int inEdgeID) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_EdgeID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_EdgeID(int value) { }

	public virtual bool Verify() { }

}

