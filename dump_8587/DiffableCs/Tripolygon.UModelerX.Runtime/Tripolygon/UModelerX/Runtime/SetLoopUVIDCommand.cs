namespace Tripolygon.UModelerX.Runtime;

public class SetLoopUVIDCommand : UVEditorCommand
{
	[SerializeField]
	internal Int32[] RestoreUVIDs; //Field offset: 0x58
	[SerializeField]
	public int UVChannel; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <FaceID>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private int <FaceHoleID>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0x78

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int FaceHoleID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int FaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] LoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] UVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SetLoopUVIDCommand() { }

	public SetLoopUVIDCommand(int uvChannel, int inFaceID, int inFaceHoleID, IEnumerable<Int32> inUVIDs) { }

	public SetLoopUVIDCommand(int uvChannel, IEnumerable<Int32> inLoopIDs, int inUVID) { }

	public SetLoopUVIDCommand(int uvChannel, IEnumerable<Int32> inLoopIDs, IEnumerable<Int32> inUVIDs) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_FaceHoleID() { }

	[CompilerGenerated]
	public int get_FaceID() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceHoleID(int value) { }

	[CompilerGenerated]
	public void set_FaceID(int value) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

}

