namespace Game.Battle.Entities.TaxPoint;

public class SettlementCashAvailableTriggerUpdater : IUpdater
{
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x10
	private readonly SettlementCashEntityModel _entity; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _wasLocked; //Field offset: 0x28

	public SettlementCashAvailableTriggerUpdater(SettlementCashEntityModel entity, INow now) { }

	public override void Update() { }

}

