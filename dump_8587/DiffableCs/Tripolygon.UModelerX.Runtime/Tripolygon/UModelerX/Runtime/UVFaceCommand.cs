namespace Tripolygon.UModelerX.Runtime;

public class UVFaceCommand : UVEditorCommand
{
	[SerializeField]
	internal Boolean[] RestoreUnwrappeds; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <Unwrapped>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <UVChannel>k__BackingField; //Field offset: 0x6C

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

	public bool Unwrapped
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVFaceCommand() { }

	public UVFaceCommand(IEnumerable<Int32> inFaceIDs, bool inUnwrapped) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public bool get_Unwrapped() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_Unwrapped(bool value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

}

