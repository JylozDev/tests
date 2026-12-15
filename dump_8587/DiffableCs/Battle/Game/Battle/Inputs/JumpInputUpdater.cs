namespace Game.Battle.Inputs;

public class JumpInputUpdater : IUpdater
{
	private const long _jumpIntentionBufferDelay = 250; //Field offset: 0x0
	private readonly InputModel _jumpInputModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly TimeModel _timeModel; //Field offset: 0x38
	private Nullable<Int64> _jumpBufferTs; //Field offset: 0x40

	public JumpInputUpdater(InputModel jumpInputModel, BattleInputModel battleInputModel, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, TimeModel timeModel) { }

	public override void Update() { }

}

