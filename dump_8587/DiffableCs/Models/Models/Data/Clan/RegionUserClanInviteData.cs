namespace Models.Data.Clan;

public class RegionUserClanInviteData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Tag>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <Emblem>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <UserName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ExpirationTs>k__BackingField; //Field offset: 0x48

	public IPrimitiveData<String> ClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanEmblemDescription> Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ExpirationTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> UserName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserClanInviteData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanName() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_Emblem() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ExpirationTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Tag() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_UserName() { }

}

