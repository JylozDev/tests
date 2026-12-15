namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench.Slot;

public class CargoProductionWorkbenchSlotTargetActions
{
	private readonly PersonalNotificationModel _notification; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly int _slotEntityId; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <Take>k__BackingField; //Field offset: 0x30

	public TargetAction Take
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchSlotTargetActions(int slotEntityId, CargoProductionWorkbenchResultCargoSlotModel slot, BattleModel battle, BattleScreenContent content, GlobalModel globalModel) { }

	[CompilerGenerated]
	public TargetAction get_Take() { }

	private void LootInvalid(LocalizedString term, PersonalNotificationActionIds id) { }

	private void TakeSlot() { }

}

