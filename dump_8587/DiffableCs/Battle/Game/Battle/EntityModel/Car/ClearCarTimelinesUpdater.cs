namespace Game.Battle.EntityModel.Car;

public class ClearCarTimelinesUpdater : IUpdater
{
	private const long TicksToKeep = 8; //Field offset: 0x0
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x10
	private readonly RotationTimeline _rotationTimeline; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20

	public ClearCarTimelinesUpdater(MovementTimeline movementTimeline, RotationTimeline rotationTimeline, TimeModel time) { }

	public override void Update() { }

}

