namespace Game.Battle.Entities.TaxPoint;

public class TaxCashPileStateUpdater : IUpdater
{
	private readonly TaxCashView _view; //Field offset: 0x10
	private readonly SettlementCashModel _taxCashModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private LootNodeState _lastState; //Field offset: 0x28

	public TaxCashPileStateUpdater(TaxCashView view, SettlementCashModel taxCashModel, TimeModel time) { }

	private int GetTaxCashIndexByAmount(int amount, Int32[] taxCashPileSizeIntervals) { }

	public override void Update() { }

}

