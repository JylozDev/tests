namespace Game.Battle.Taxes.Dialog;

public class CloseTaxDialogOnCashLockUpdater : IUpdater
{
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x10
	private readonly IScreenModel _screenModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public CloseTaxDialogOnCashLockUpdater(SettlementCashModel settlementCashModel, IScreenModel screenModel, INow now) { }

	public override void Update() { }

}

