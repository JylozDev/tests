namespace Tripolygon.UModelerX.Runtime;

public class KillHolesInFaceCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceHoleIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <DeselectAll>k__BackingField; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool DeselectAll
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] FaceHoleIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KillHolesInFaceCommand() { }

	public KillHolesInFaceCommand(List<Int32> inFaceHoleIDs, bool bInDeselectAll) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_DeselectAll() { }

	[CompilerGenerated]
	public Int32[] get_FaceHoleIDs() { }

	[CompilerGenerated]
	public void set_DeselectAll(bool value) { }

	[CompilerGenerated]
	public void set_FaceHoleIDs(Int32[] value) { }

}

