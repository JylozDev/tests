namespace Tripolygon.UModelerX.Runtime;

public class UVUpdateFaceUnwrapCommand : UVEditorCommand
{
	[SerializeField]
	internal Byte[] RestoreUnwrappedChannels; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x60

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

	public UVUpdateFaceUnwrapCommand(IEnumerable<Int32> inFaceIDs) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

}

