namespace Game.Battle.Taxes.Dialog.Tabs;

public class TaxCollectionClanTabUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly TaxCollectionDialogModel _taxDialogModel; //Field offset: 0x18
	private readonly TaxCollectionClanModel _taxClanModel; //Field offset: 0x20
	private readonly TaxCollectionDialogView _taxDialogView; //Field offset: 0x28
	private readonly ClanEmblemViewDescriptions _clanEmblemDescriptions; //Field offset: 0x30
	private long _lastMoneyAmount; //Field offset: 0x38

	public TaxCollectionClanTabUpdater(GlobalModel globalModel, TaxCollectionDialogModel taxDialogModel, TaxCollectionDialogView taxDialogView, LocalizedString buttonText, ClanEmblemViewDescriptions clanEmblemDescriptions) { }

	public override void Update() { }

	private void UpdateClan() { }

	private void UpdateTakeButton() { }

	private void UpdateTaxes() { }

	private void UpdateTip() { }

}

