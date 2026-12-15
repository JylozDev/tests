namespace Game.Battle.Player;

public class InterruptProgressActionInputUpdater : IUpdater
{
	private readonly float _interruptionDotMinThreshold; //Field offset: 0x10
	private readonly PlayerMovementInputModel _playerMovementInput; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x30
	private readonly TimeModel _time; //Field offset: 0x38
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48
	private bool _isProlongedActionInterrupted; //Field offset: 0x49
	private bool _isStopped; //Field offset: 0x4A
	private Vector2 _initialMoveDirection; //Field offset: 0x4C

	public InterruptProgressActionInputUpdater(PlayerMovementInputModel playerMovementInput, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, ProlongedActionProcessModel prolongedActionProcessModel) { }

	private bool BecomingRobberOrChangeCopEquipInsideCar() { }

	private bool CheckLoot() { }

	private bool HasProgressActionInput() { }

	private bool IsActionInProgress(bool isEmotionActive) { }

	private bool IsDirectionChanged() { }

	public override void Update() { }

}

