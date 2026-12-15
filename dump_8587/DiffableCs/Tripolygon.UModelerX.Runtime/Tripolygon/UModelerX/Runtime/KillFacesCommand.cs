namespace Tripolygon.UModelerX.Runtime;

public class KillFacesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x60
	public bool DeselectAll; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KillFacesCommand() { }

	public KillFacesCommand(IEnumerable<Int32> inFaceIDs, bool bInDeselectAll) { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

}

