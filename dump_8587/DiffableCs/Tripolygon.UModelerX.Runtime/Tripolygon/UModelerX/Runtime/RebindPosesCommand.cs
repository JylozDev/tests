namespace Tripolygon.UModelerX.Runtime;

public class RebindPosesCommand : RiggingCommand
{
	public Vector3[] backupPositions; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public RebindPosesCommand() { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

}

