namespace Epic.OnlineServices.AntiCheatClient;

public struct GetPersistentSettingOptions
{
	[CompilerGenerated]
	private AntiCheatClientPersistentSetting <Setting>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <OutValueStringBufferLength>k__BackingField; //Field offset: 0x4

	public uint OutValueStringBufferLength
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatClientPersistentSetting Setting
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_OutValueStringBufferLength() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatClientPersistentSetting get_Setting() { }

	[CompilerGenerated]
	public void set_OutValueStringBufferLength(uint value) { }

	[CompilerGenerated]
	public void set_Setting(AntiCheatClientPersistentSetting value) { }

}

