namespace Tripolygon.UModelerX.Runtime;

public class AssignMatIDCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <MatID>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <originalMatIDs>k__BackingField; //Field offset: 0x68

	[ValidationNotNull]
	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int MatID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private Int32[] originalMatIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AssignMatIDCommand() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public int get_MatID() { }

	[CompilerGenerated]
	public Int32[] get_originalMatIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_MatID(int value) { }

	[CompilerGenerated]
	private void set_originalMatIDs(Int32[] value) { }

}

