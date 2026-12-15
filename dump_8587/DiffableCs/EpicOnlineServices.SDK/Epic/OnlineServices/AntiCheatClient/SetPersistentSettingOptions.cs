namespace Epic.OnlineServices.AntiCheatClient;

public struct SetPersistentSettingOptions
{
	[CompilerGenerated]
	private AntiCheatClientPersistentSetting <Setting>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SetPersistentSettingOptionsValue <Value>k__BackingField; //Field offset: 0x8

	public AntiCheatClientPersistentSetting Setting
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public SetPersistentSettingOptionsValue Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 29
		[CompilerGenerated]
		 set { } //Length: 36
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatClientPersistentSetting get_Setting() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SetPersistentSettingOptionsValue get_Value() { }

	[CompilerGenerated]
	public void set_Setting(AntiCheatClientPersistentSetting value) { }

	[CompilerGenerated]
	public void set_Value(SetPersistentSettingOptionsValue value) { }

}

