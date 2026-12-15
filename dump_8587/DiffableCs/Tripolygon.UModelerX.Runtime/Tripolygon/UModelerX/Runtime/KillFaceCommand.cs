namespace Tripolygon.UModelerX.Runtime;

public class KillFaceCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <FaceID>k__BackingField; //Field offset: 0x58

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int FaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public KillFaceCommand() { }

	public KillFaceCommand(int inFaceID) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_FaceID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	internal virtual void OnPostUndo() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceID(int value) { }

	public virtual bool Verify() { }

}

