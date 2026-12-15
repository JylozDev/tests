namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerUseAbilityOptions
{
	[CompilerGenerated]
	private IntPtr <PlayerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <AbilityId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <AbilityDurationMs>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private uint <AbilityCooldownMs>k__BackingField; //Field offset: 0x10

	public uint AbilityCooldownMs
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint AbilityDurationMs
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint AbilityId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPtr PlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AbilityCooldownMs() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AbilityDurationMs() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AbilityId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_PlayerHandle() { }

	[CompilerGenerated]
	public void set_AbilityCooldownMs(uint value) { }

	[CompilerGenerated]
	public void set_AbilityDurationMs(uint value) { }

	[CompilerGenerated]
	public void set_AbilityId(uint value) { }

	[CompilerGenerated]
	public void set_PlayerHandle(IntPtr value) { }

}

