namespace Game.Battle.Inputs;

public class CrouchInputUpdater : IUpdater
{
	private readonly InputModel _crouchInputModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly InputIntentionModel _sprintIntentionModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x40
	private readonly CrouchSitDownModel _crouchSitDownModel; //Field offset: 0x48
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x50

	public CrouchInputUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel notificationModel, LocalizationKeys localizationKeys, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel) { }

	private bool IsDisableCrouch() { }

	public override void Update() { }

}

