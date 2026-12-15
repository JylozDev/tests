namespace Models.Models.IPartyMemberAccessModel;

public interface IPartyMemberAccessModel
{

	public bool HasPlotAccess(int characterId, int targetEntityId) { }

	public bool HasPlotAccess(int characterId, PlotModel plotModel) { }

	public bool HasSettlementLocationEntityAccess(int characterId) { }

	public bool IsSameParty(long firstPublicId, long secondPublicId) { }

}

