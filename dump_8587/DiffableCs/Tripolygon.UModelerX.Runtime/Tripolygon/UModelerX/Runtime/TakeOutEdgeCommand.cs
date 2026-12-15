namespace Tripolygon.UModelerX.Runtime;

public class TakeOutEdgeCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private int <SplitEdgeID>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <KillVertex>k__BackingField; //Field offset: 0x64

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool KillVertex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int SplitEdgeID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TakeOutEdgeCommand() { }

	public TakeOutEdgeCommand(int inSplitEdgeID, bool inKillVertex) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_KillVertex() { }

	[CompilerGenerated]
	public int get_SplitEdgeID() { }

	[CompilerGenerated]
	public void set_KillVertex(bool value) { }

	[CompilerGenerated]
	public void set_SplitEdgeID(int value) { }

}

