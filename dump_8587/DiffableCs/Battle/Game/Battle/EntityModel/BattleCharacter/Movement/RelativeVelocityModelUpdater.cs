namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class RelativeVelocityModelUpdater : IUpdater
{
	private readonly CharacterRelativeVelocityModel _relativeVelocityModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly CharacterSpeedModel _characterSpeedModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x30
	private readonly RotationTimeline _rotationTimeline; //Field offset: 0x38
	private readonly CharacterRotationModel _characterRotation; //Field offset: 0x40
	private readonly CharacterVelocityModel _characterVelocityModel; //Field offset: 0x48
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerStateModel; //Field offset: 0x50
	private readonly float _dt; //Field offset: 0x58
	private long _lastTs; //Field offset: 0x60

	public RelativeVelocityModelUpdater(CharacterRelativeVelocityModel relativeVelocityModel, INow now, CharacterSpeedModel characterSpeedModel, TimeModel time, MovementTimeline movementTimeline, RotationTimeline rotationTimeline, CharacterVelocityModel velocityModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerStateModel) { }

	public override void Update() { }

}

