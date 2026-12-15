namespace Tripolygon.UModelerX.Runtime;

public class ReplaceEdMeshCommand : UMXModelerCommandBase
{
	[SerializeField]
	private EdMesh oldEdMesh; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EdMesh <NewEdMesh>k__BackingField; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public EdMesh NewEdMesh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ReplaceEdMeshCommand() { }

	public ReplaceEdMeshCommand(EdMesh inNewEdMesh) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public EdMesh get_NewEdMesh() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_NewEdMesh(EdMesh value) { }

}

