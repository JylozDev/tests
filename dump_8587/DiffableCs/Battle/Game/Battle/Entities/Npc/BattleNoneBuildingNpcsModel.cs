namespace Game.Battle.Entities.Npc;

public class BattleNoneBuildingNpcsModel : IEnumerable<BattleNpcModel>, IEnumerable
{
	private List<BattleNpcModel> _models; //Field offset: 0x10

	public BattleNoneBuildingNpcsModel(BattleModeDescription battleMode, LocationDescription locationDescription, SectorDescription sectorDescription, RegionUserSettlementModel settlementModel) { }

	public override IEnumerator<BattleNpcModel> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

