namespace Game.Battle.Entities.TaxPoint;

public class TaxCashPileTargetActions
{
	private readonly SettlementCashEntityModel _entity; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <TakeCash>k__BackingField; //Field offset: 0x30

	public TargetAction TakeCash
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TaxCashPileTargetActions(BattleScreenContent content, SettlementCashEntityModel entity, BattleModel battleModel, GlobalModel globalModel) { }

	[CompilerGenerated]
	public TargetAction get_TakeCash() { }

	private void LootCash() { }

	private void Unavailable(LocalizedString error, PersonalNotificationActionIds id) { }

}

