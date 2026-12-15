namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadePositionDebugViewUpdater : IUpdater
{
	private readonly SetMovementModel _setMovement; //Field offset: 0x10
	private readonly bool _enabled; //Field offset: 0x18
	private readonly Color _positionColor; //Field offset: 0x1C
	private readonly List<Vector3> _trajectory; //Field offset: 0x30
	private readonly Color _trajectoryColor; //Field offset: 0x38

	public GrenadePositionDebugViewUpdater(SetMovementModel setMovement, bool enabled) { }

	public override void Update() { }

}

