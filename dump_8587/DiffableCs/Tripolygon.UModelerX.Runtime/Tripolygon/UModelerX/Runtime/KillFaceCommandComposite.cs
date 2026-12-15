namespace Tripolygon.UModelerX.Runtime;

public class KillFaceCommandComposite : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private int <FaceID>k__BackingField; //Field offset: 0x60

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

	public KillFaceCommandComposite() { }

	public KillFaceCommandComposite(int inFaceID) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_FaceID() { }

	[CompilerGenerated]
	public void set_FaceID(int value) { }

	public virtual bool Verify() { }

}

