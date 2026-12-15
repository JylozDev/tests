namespace Models.Data.Party;

public class PlayerPartyData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <InParty>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattlePartyData <Party>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BattlePartyMembersData <Members>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Boolean> InParty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyMembersData Members
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyData Party
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerPartyData(BattlePartyData partyData, BattlePartyMembersData membersData, bool inParty) { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_InParty() { }

	[CompilerGenerated]
	public BattlePartyMembersData get_Members() { }

	[CompilerGenerated]
	public BattlePartyData get_Party() { }

}

