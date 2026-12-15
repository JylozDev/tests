namespace Epic.OnlineServices.AntiCheatClient;

public struct GetSystemRequirementStatusOptions
{
	[CompilerGenerated]
	private AntiCheatCommonClientSystemConfig <ClientSystemConfig>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <OutReasonLength>k__BackingField; //Field offset: 0x4

	public AntiCheatCommonClientSystemConfig ClientSystemConfig
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public uint OutReasonLength
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientSystemConfig get_ClientSystemConfig() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_OutReasonLength() { }

	[CompilerGenerated]
	public void set_ClientSystemConfig(AntiCheatCommonClientSystemConfig value) { }

	[CompilerGenerated]
	public void set_OutReasonLength(uint value) { }

}

