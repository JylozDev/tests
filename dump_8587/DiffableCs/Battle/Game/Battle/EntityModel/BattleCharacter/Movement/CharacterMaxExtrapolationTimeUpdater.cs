namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class CharacterMaxExtrapolationTimeUpdater : IUpdater
{
	private const long _inFlightMaxExtrapolationTime = 80; //Field offset: 0x0
	private const long _notInFlightMaxExtrapolationTime = 300; //Field offset: 0x0
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x10
	private readonly MovementTimeline _movementTimeline; //Field offset: 0x18

	public CharacterMaxExtrapolationTimeUpdater(IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, MovementTimeline movementTimeline) { }

	public override void Update() { }

}

