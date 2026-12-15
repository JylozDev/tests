namespace Models.Models.IPartyMemberAccessModel;

public class PartyMemberAccessModel : IPartyMemberAccessModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly IParties _parties; //Field offset: 0x18
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x20
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x28

	public PartyMemberAccessModel(WorldEntitiesModel worldEntitiesModel, IParties parties, ICharacterSlotsModel characterSlotsModel, ISettlementHelperModel settlementHelperModel) { }

	public override bool HasPlotAccess(int characterId, int targetEntityId) { }

	public override bool HasPlotAccess(int characterId, PlotModel plotModel) { }

	public override bool HasSettlementLocationEntityAccess(int characterId) { }

	private bool IsPartyContainsMember(PartyModel partyModel, long targetMemberPublicId) { }

	private bool IsPartyContainsSettlementOwnerOrPlotOwner(PartyModel partyModel) { }

	public override bool IsSameParty(long firstPublicId, long secondPublicId) { }

	private bool TryGetParty(long publicId, out PartyModel partyModel) { }

}

