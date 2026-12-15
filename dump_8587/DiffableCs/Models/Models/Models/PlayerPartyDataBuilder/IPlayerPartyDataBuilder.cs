namespace Models.Models.PlayerPartyDataBuilder;

public interface IPlayerPartyDataBuilder
{

	public PlayerPartyData BuildClientData() { }

	public PlayerPartyData BuildNoPartyData() { }

	public PlayerPartyData BuildPartyData(int entityId, BattlePartyData partyData, IEnumerable<Int32> partyMembers, IDictionary<Int32, BattleCharacterData> charactersData, IDictionary<Int32, PlayerBattleData> playersData, WorldEntitiesModel worldEntitiesModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel) { }

	public PlayerPartyData BuildSingleMemberPartyData(BattlePartyData partyData) { }

}

