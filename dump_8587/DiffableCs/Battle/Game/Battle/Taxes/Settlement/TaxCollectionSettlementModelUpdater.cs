namespace Game.Battle.Taxes.Settlement;

public class TaxCollectionSettlementModelUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SettlementModel _settlementModel; //Field offset: 0x18
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x20
	private readonly TaxCollectionSettlementModel _taxSettlementModel; //Field offset: 0x28
	private readonly bool _isPlayerOwner; //Field offset: 0x30
	private readonly string _unknownOwner; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40

	public TaxCollectionSettlementModelUpdater(BattleModel battleModel, GlobalModel globalModel, LocalizedString unknownOwner, INow now) { }

	public override void Update() { }

}

