namespace Game.Battle.Entities.BuyerEntity;

public class BuyerCashLootPointTargetActions
{
	private readonly GameObject _soundEmitter; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly int _cashLootPointId; //Field offset: 0x20
	private readonly CashLootNodeView _view; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TargetAction <TakeCashLootAction>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <ArrestCashLootAction>k__BackingField; //Field offset: 0x48

	public TargetAction ArrestCashLootAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction TakeCashLootAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuyerCashLootPointTargetActions(int cashLootPointId, CashLootNodeView view, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	private void ArrestCashLoot() { }

	[CompilerGenerated]
	public TargetAction get_ArrestCashLootAction() { }

	[CompilerGenerated]
	public TargetAction get_TakeCashLootAction() { }

	private void TakeCashLoot() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

