namespace Game.Battle.Party;

public class ClientPartyMemberAccessModel : IPartyMemberAccessModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly BattleConnectionModel _battleConnectionModel; //Field offset: 0x20
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x28
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x30

	public ClientPartyMemberAccessModel(WorldEntitiesModel worldEntitiesModel, PartyModel partyModel, BattleConnectionModel battleConnectionModel, ICharacterSlotsModel characterSlotsModel, ISettlementHelperModel settlementHelperModel) { }

	public override bool HasPlotAccess(int characterId, int targetEntityId) { }

	public override bool HasPlotAccess(int characterId, PlotModel plotModel) { }

	public override bool HasSettlementLocationEntityAccess(int characterId) { }

	private bool IsPartyContainsMember(long targetMemberPublicId) { }

	private bool IsPartyContainsSettlementOwnerOrPlotOwner() { }

	public override bool IsSameParty(long firstPublicId, long secondPublicId) { }

}

