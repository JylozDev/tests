namespace Game.Battle.Taxes.Dialog.Tabs;

public class TaxCollectionSettlementTabUpdater : IUpdater
{
	private readonly TaxCollectionDialogModel _taxDialogModel; //Field offset: 0x10
	private readonly TaxCollectionSettlementModel _taxSettlementModel; //Field offset: 0x18
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x20
	private readonly TaxCollectionDialogView _taxDialogView; //Field offset: 0x28
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x30
	private readonly string _hiddenInfo; //Field offset: 0x38
	private long _lastMoneyAmount; //Field offset: 0x40

	public TaxCollectionSettlementTabUpdater(SettlementCashModel settlementCashModel, TaxCollectionDialogModel taxDialogModel, TaxCollectionDialogView taxDialogView, LocalizedString buttonText, SectorDescription sectorDescription, GlobalModel globalModel, Text hiddenInfoLabel) { }

	public override void Update() { }

	private void UpdateOwner() { }

	private void UpdateTakeButton() { }

	private void UpdateTaxes() { }

	private void UpdateTip() { }

}

