namespace Tripolygon.UModelerX.Runtime;

public class CreateUVCommand : UMXModelerCommandBase
{
	[SerializeField]
	private int newUVID; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <VertexID>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <UVPos>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <NewUVID>k__BackingField; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public private int NewUVID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Vector2 UVPos
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int VertexID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public CreateUVCommand() { }

	public CreateUVCommand(int inVertexID, Vector2 inUVPos) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_NewUVID() { }

	[CompilerGenerated]
	public Vector2 get_UVPos() { }

	[CompilerGenerated]
	public int get_VertexID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_NewUVID(int value) { }

	[CompilerGenerated]
	public void set_UVPos(Vector2 value) { }

	[CompilerGenerated]
	public void set_VertexID(int value) { }

}

