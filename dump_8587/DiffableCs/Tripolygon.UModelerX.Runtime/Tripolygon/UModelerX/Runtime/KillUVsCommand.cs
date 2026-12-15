namespace Tripolygon.UModelerX.Runtime;

public class KillUVsCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Int32[] UVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KillUVsCommand() { }

	public KillUVsCommand(List<Int32> inUVIDs) { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

}

