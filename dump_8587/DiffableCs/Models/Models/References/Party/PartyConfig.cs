namespace Models.References.Party;

[BinarySerializable]
public class PartyConfig
{
	[CompilerGenerated]
	private readonly long <InviteTimeout>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ReadyCheckTimeDuration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <ShooterJoinTime>k__BackingField; //Field offset: 0x20

	public long InviteTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ReadyCheckTimeDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ShooterJoinTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyConfig(long inviteTimeout, long readyCheckTimeDuration, long shooterJoinTime) { }

	[CompilerGenerated]
	public long get_InviteTimeout() { }

	[CompilerGenerated]
	public long get_ReadyCheckTimeDuration() { }

	[CompilerGenerated]
	public long get_ShooterJoinTime() { }

}

