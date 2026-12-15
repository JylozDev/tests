namespace Game.Battle.Inputs;

public class TouchQuickSlotsInputUpdater : IUpdater
{
	private readonly QuickSlotsInputModel _quickSlotsInputModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private QuickSlotDescription _triggeredSlot; //Field offset: 0x38

	public TouchQuickSlotsInputUpdater(QuickSlotsInputModel quickSlotsInputModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys) { }

	private void ClearInput() { }

	private QuickSlotDescription GetTriggeredSlot() { }

	public override void Update() { }

}

