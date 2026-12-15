namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class ClearTimelineReviveUpdater : IUpdater
{
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x10
	private readonly RotationTimeline _lookRotationTimeline; //Field offset: 0x18
	private readonly RotationTimeline _rotationTimeline; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x28
	private BattleCharacterState _oldState; //Field offset: 0x30

	public ClearTimelineReviveUpdater(MovementTimeline movementTimeline, RotationTimeline lookRotationTimeline, RotationTimeline rotationTimeline, IBattleCharacterStateModel stateModel) { }

	public override void Update() { }

}

