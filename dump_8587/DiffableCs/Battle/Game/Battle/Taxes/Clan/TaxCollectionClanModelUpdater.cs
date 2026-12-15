namespace Game.Battle.Taxes.Clan;

public class TaxCollectionClanModelUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly SettlementModel _settlementModel; //Field offset: 0x18
	private readonly TaxCollectionClanModel _taxClanModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28

	public TaxCollectionClanModelUpdater(GlobalModel globalModel, BattleModel battleModel, INow now) { }

	public override void Update() { }

}

