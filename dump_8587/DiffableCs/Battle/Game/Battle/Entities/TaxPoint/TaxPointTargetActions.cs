namespace Game.Battle.Entities.TaxPoint;

public class TaxPointTargetActions
{
	private readonly LocationSettlementCashDescription _settlementCashDescription; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x20
	private readonly TaxCollectionDialogModel _taxCollectionDialogModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <TakeTaxes>k__BackingField; //Field offset: 0x30

	public TargetAction TakeTaxes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TaxPointTargetActions(LocationSettlementCashDescription settlementCashDescription, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	private void <OpenTaxCollectionDialog>g__ShowDialog|5_0() { }

	[CompilerGenerated]
	public TargetAction get_TakeTaxes() { }

	private void OpenTaxCollectionDialog() { }

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

}

