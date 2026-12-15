namespace Tripolygon.UModelerX.Runtime;

public abstract class UVPositionCommand : UVEditorCommand
{
	[SerializeField]
	internal Int32[] LoopIDs; //Field offset: 0x58
	[SerializeField]
	internal Int32[] UVIDs; //Field offset: 0x60
	[SerializeField]
	internal Vector2[] OriginalUVs; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <UVChannel>k__BackingField; //Field offset: 0x70

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected UVPositionCommand() { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	protected void PlaneUnwrap(int faceID, PlaneEx plane) { }

	private void SaveUVs() { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

	protected void UpdateLoops() { }

}

