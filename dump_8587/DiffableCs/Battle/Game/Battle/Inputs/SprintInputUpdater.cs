namespace Game.Battle.Inputs;

public class SprintInputUpdater : IUpdater
{
	private readonly InputModel _sprintInputModel; //Field offset: 0x10
	private readonly InputIntentionModel _sprintIntentionModel; //Field offset: 0x18
	private readonly ShotInputLockModel _shotInputLockModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly PlayerMovementInputModel _moveModel; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48
	private bool _wasSprintTriggered; //Field offset: 0x50
	private bool _wasShotSprintTargetState; //Field offset: 0x51
	private bool _isSprintIntentionLocked; //Field offset: 0x52
	private bool _wasEmotionActive; //Field offset: 0x53

	public SprintInputUpdater(InputModel sprintInputModel, InputIntentionModel sprintIntentionModel, ShotInputLockModel shotInputLockModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, PlayerMovementInputModel moveModel, PersonalNotificationModel personalNotificationModel, UnavailableTargetActionsKeys unavailableKeys) { }

	private bool CanSprint() { }

	private bool IsSprintCancelRequested() { }

	private bool IsSprintInterrupt(WeaponReloadModel weaponReload, IntentionModel reloadIntention, SurrenderModel surrenderModel, ItemActionProcessModel itemActionProcess, CrouchModel crouch) { }

	private bool IsSprintTargetStateCheckDirection(bool isSprintTriggered, bool isSprintInterrupt) { }

	private bool IsTargetStateHoldMode(bool isSprintTriggered, bool isSprintInterruptActive) { }

	private bool IsTargetStatePressMode(bool isSprintTriggered, bool isSprintInterruptActive) { }

	private void NotifySprintWithCargo(bool wasIntention, bool hasIntention, BattleCharacterModel server) { }

	public override void Update() { }

	private void UpdateShotLock(bool isShotSprintTargetState) { }

	private void UpdateSprintData(bool isSprintTriggered, bool isSprintTargetState) { }

	private void UpdateSprintInput(BattleCharacterModel server, bool isSprintTargetState, bool isEmotionActive) { }

	private void UpdateSprintIntentionLock(bool isEmotionActive, bool isSprintTargetState) { }

}

