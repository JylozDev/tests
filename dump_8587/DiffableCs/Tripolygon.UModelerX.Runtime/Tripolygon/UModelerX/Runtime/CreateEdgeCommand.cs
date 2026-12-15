namespace Tripolygon.UModelerX.Runtime;

public class CreateEdgeCommand : UMXModelerCommandBase
{
	[SerializeField]
	private int newEdgeID; //Field offset: 0x58
	[SerializeField]
	private bool bNewEdgeAliveBeforeRemoval; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private int <V0ID>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <V1ID>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private int <ReservedEdgeID>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <NewEdgeID>k__BackingField; //Field offset: 0x6C

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool IsNewEdgeAliveBeforeRemoval
	{
		 get { } //Length: 5
	}

	public private int NewEdgeID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int ReservedEdgeID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int V0ID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int V1ID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public CreateEdgeCommand() { }

	public CreateEdgeCommand(int inV0ID, int inV1ID, int inReservedEdgeID = -1) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	public bool get_IsNewEdgeAliveBeforeRemoval() { }

	[CompilerGenerated]
	public int get_NewEdgeID() { }

	[CompilerGenerated]
	public int get_ReservedEdgeID() { }

	[CompilerGenerated]
	public int get_V0ID() { }

	[CompilerGenerated]
	public int get_V1ID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_NewEdgeID(int value) { }

	[CompilerGenerated]
	public void set_ReservedEdgeID(int value) { }

	[CompilerGenerated]
	public void set_V0ID(int value) { }

	[CompilerGenerated]
	public void set_V1ID(int value) { }

}

