namespace Tripolygon.UModelerX.Runtime;

public class ClearRiggingCommand : RiggingCommand
{
	public BoneWeight[] backupBoneWeights; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public ClearRiggingCommand(UModelerXEditableMesh modeler) { }

	public virtual EdBuildHint get_BuildHint() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

