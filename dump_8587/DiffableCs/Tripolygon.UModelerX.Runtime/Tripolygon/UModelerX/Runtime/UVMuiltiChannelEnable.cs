namespace Tripolygon.UModelerX.Runtime;

public class UVMuiltiChannelEnable : UVEditorCommand
{
	[CompilerGenerated]
	private int <UVChannel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <ChannelEnable>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private bool <BackupChannelEnable>k__BackingField; //Field offset: 0x5D

	public bool BackupChannelEnable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool ChannelEnable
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

	public UVMuiltiChannelEnable(UModelerXEditableMesh modelerMesh, int uvChannel, bool channelEnable) { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public bool get_BackupChannelEnable() { }

	[CompilerGenerated]
	public bool get_ChannelEnable() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_BackupChannelEnable(bool value) { }

	[CompilerGenerated]
	public void set_ChannelEnable(bool value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

}

