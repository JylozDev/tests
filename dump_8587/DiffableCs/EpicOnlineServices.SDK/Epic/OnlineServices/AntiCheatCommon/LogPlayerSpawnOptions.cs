namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerSpawnOptions
{
	[CompilerGenerated]
	private IntPtr <SpawnedPlayerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <TeamId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <CharacterId>k__BackingField; //Field offset: 0xC

	public uint CharacterId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPtr SpawnedPlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint TeamId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_CharacterId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_SpawnedPlayerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_TeamId() { }

	[CompilerGenerated]
	public void set_CharacterId(uint value) { }

	[CompilerGenerated]
	public void set_SpawnedPlayerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_TeamId(uint value) { }

}

