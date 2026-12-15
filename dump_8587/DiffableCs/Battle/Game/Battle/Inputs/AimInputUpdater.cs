namespace Game.Battle.Inputs;

public class AimInputUpdater : IUpdater
{
	private readonly InputModel _aimInputModel; //Field offset: 0x10
	private readonly InputModel _jumpInputModel; //Field offset: 0x18
	private readonly AutoAimIntentionModel _autoAimIntentionModel; //Field offset: 0x20
	private readonly InputIntentionModel _sprintIntentionModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x38
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x40
	private bool _wasInProlongedInteraction; //Field offset: 0x48
	private bool _isHoldConsumedByProlongedInteraction; //Field offset: 0x49

	public AimInputUpdater(InputModel aimInputModel, InputModel jumpInputModel, AutoAimIntentionModel autoAimIntentionModel, InputIntentionModel sprintIntentionModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InventoryDialogModel inventoryDialogModel) { }

	private void InterruptAim(BattleCharacterModel serverModel) { }

	public override void Update() { }

	private void UpdateAimHoldMode(bool serverTargetAiming) { }

	private void UpdateAimPressMode(bool serverTargetAiming) { }

	private void UpdateHoldConsumedByProlongedInteraction(bool isInProlongedInteraction) { }

	private void UpdateSprintIntention(bool serverTargetAiming, bool hasWeapon) { }

}

