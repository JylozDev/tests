namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class ClearTimelineUpdater : IUpdater
{
	private const long TicksToKeep = 8; //Field offset: 0x0
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x10
	private readonly RotationTimeline _lookRotationTimeline; //Field offset: 0x18
	private readonly RotationTimeline _rotationTimeline; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28

	public ClearTimelineUpdater(MovementTimeline movementTimeline, RotationTimeline lookRotationTimeline, RotationTimeline rotationTimeline, TimeModel time) { }

	public override void Update() { }

}

