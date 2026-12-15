namespace Game.Battle.EntityModel.Player.Movement;

public class PlayerMovementInterpolationUpdater : IUpdater
{
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x10
	private readonly ITransformModel _transform; //Field offset: 0x18
	private readonly SetMovementModel _setMovement; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private long _tickIndex; //Field offset: 0x30
	private long _oldTs; //Field offset: 0x38

	public PlayerMovementInterpolationUpdater(ITransformModel transform, SetMovementModel setMovement, MovementTimeline movementTimeline, TimeModel time) { }

	public override void Update() { }

}

