namespace Tripolygon.UModelerX.Runtime;

public class SetEnableMultiChannelUVCommand : UVEditorCommand
{
	[SerializeField]
	public int UVChannel; //Field offset: 0x58
	[SerializeField]
	public bool ChannelEnable; //Field offset: 0x5C
	[SerializeField]
	private bool ChannelEnableBackup; //Field offset: 0x5D
	[SerializeField]
	private Int32[] multiUVChannelUVID; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public SetEnableMultiChannelUVCommand() { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

