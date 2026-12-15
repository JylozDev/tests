namespace Models.Data.Party;

public class BattlePartyMembersData : ReferenceMapData<PartyMemberSlotDescription, BattlePartyMemberData>
{

	public BattlePartyMembersData(ReadOnlyEnum<PartyMemberSlotDescription> enum, Func<PartyMemberSlotDescription, BattlePartyMemberData> build) { }

}

