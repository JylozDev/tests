namespace Models.References.Clan;

[BinarySerializable]
public class ClanConfig
{
	[CompilerGenerated]
	private readonly int <MaxDescriptionLength>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <CreateCoinsAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly long <CreateClanCooldown>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <JoinClanCooldown>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxMembersCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <ClanMaxRequestsCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly long <RequestExpirationTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <InviteExpirationTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <AvailableForJoinClansListMaxCount>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <GetInfoResourceDescription>k__BackingField; //Field offset: 0x48

	public int AvailableForJoinClansListMaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ClanMaxRequestsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long CreateClanCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CreateCoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ExpiringResourceDescription GetInfoResourceDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long InviteExpirationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long JoinClanCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxDescriptionLength
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxMembersCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RequestExpirationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanConfig(int maxDescriptionLength, int createCoinsAmount, long createClanCooldown, long joinClanCooldown, int maxMembersCount, int clanMaxRequestsCount, long requestExpirationTime, long inviteExpirationTime, int availableForJoinClansListMaxCount, ExpiringResourceDescription getInfoResourceDescription) { }

	[CompilerGenerated]
	public int get_AvailableForJoinClansListMaxCount() { }

	[CompilerGenerated]
	public int get_ClanMaxRequestsCount() { }

	[CompilerGenerated]
	public long get_CreateClanCooldown() { }

	[CompilerGenerated]
	public int get_CreateCoinsAmount() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_GetInfoResourceDescription() { }

	[CompilerGenerated]
	public long get_InviteExpirationTime() { }

	[CompilerGenerated]
	public long get_JoinClanCooldown() { }

	[CompilerGenerated]
	public int get_MaxDescriptionLength() { }

	[CompilerGenerated]
	public int get_MaxMembersCount() { }

	[CompilerGenerated]
	public long get_RequestExpirationTime() { }

}

