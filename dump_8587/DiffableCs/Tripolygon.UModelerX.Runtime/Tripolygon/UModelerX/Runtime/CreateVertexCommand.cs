namespace Tripolygon.UModelerX.Runtime;

public class CreateVertexCommand : UMXModelerCommandBase
{
	[SerializeField]
	private int newVertexID; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Pos>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private int <NewVertexID>k__BackingField; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public private int NewVertexID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Vector3 Pos
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public CreateVertexCommand() { }

	public CreateVertexCommand(Vector3 inPos) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_NewVertexID() { }

	[CompilerGenerated]
	public Vector3 get_Pos() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_NewVertexID(int value) { }

	[CompilerGenerated]
	public void set_Pos(Vector3 value) { }

}

