namespace Game.Battle.Taxes.Dialog.Tabs;

public class TaxCollectionTabNotificationUpdater : IUpdater
{
	private readonly TaxCollectionSettlementModel _taxSettlementModel; //Field offset: 0x10
	private readonly TaxCollectionClanModel _taxClanModel; //Field offset: 0x18
	private readonly TaxCollectionDialogModel _taxCollectionModel; //Field offset: 0x20
	private readonly TaxCollectionDialogView _taxCollectionDialog; //Field offset: 0x28
	private readonly IPrimitiveData<Int64> _taxSettlementCooldownEndTs; //Field offset: 0x30
	private readonly IPrimitiveData<Int64> _taxClanCooldownEndTs; //Field offset: 0x38
	private bool _canPlayerTake; //Field offset: 0x40
	private Nullable<TaxType> _lastTab; //Field offset: 0x44

	public TaxCollectionTabNotificationUpdater(TaxCollectionDialogModel taxCollectionModel, TaxCollectionDialogView taxCollectionDialog, GlobalModel globalModel) { }

	private bool CanPlayerTakeClanTax() { }

	private bool CanPlayerTakeInCurrentTab(TaxType lastTab) { }

	private bool CanPlayerTakeSettlementTax() { }

	private void SetClanNotification() { }

	private void SetSettlementNotification() { }

	public override void Update() { }

	private void UpdateTaxCollectionPrefsData() { }

}

