namespace Models.Data.Party;

public class UserPartyInviteData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Nickname>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EndTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <PartyId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> PartyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserPartyInviteData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Nickname() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_PartyId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

}

