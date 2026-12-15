namespace Game.Battle.Inputs;

public class MeleeAttackInputUpdater : IUpdater
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x18
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntities; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly InputModel _meleeAttackInput; //Field offset: 0x38
	private readonly InputModel _shotInputModel; //Field offset: 0x40
	private readonly InputIntentionModel _sprintIntentionModel; //Field offset: 0x48
	private readonly InputModel _sprintInputModel; //Field offset: 0x50
	private readonly ShotInputLockModel _shotInputLockModel; //Field offset: 0x58

	public MeleeAttackInputUpdater(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, LocalizationKeys localizationKeys) { }

	public override void Update() { }

}

