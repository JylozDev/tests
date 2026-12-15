namespace Models.Data.Clan;

public class RegionUserClanRequestData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ExpirationTs>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<String> ClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ExpirationTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserClanRequestData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ExpirationTs() { }

}

