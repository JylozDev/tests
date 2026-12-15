namespace Tripolygon.UModelerX.Runtime;

public class MovePivotCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <OldPosition>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <NewPosition>k__BackingField; //Field offset: 0x64

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Vector3 NewPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private Vector3 OldPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public MovePivotCommand() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Vector3 get_NewPosition() { }

	[CompilerGenerated]
	public Vector3 get_OldPosition() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_NewPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_OldPosition(Vector3 value) { }

}

