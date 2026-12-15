namespace Tripolygon.UModelerX.Runtime;

public class KillHoleInFaceCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <FaceHoleID>k__BackingField; //Field offset: 0x58

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int FaceHoleID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public KillHoleInFaceCommand() { }

	public KillHoleInFaceCommand(int inFaceHoleID) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_FaceHoleID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	internal virtual void OnPostUndo() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceHoleID(int value) { }

	public virtual bool Verify() { }

}

