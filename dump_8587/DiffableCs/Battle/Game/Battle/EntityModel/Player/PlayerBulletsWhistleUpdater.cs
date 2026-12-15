namespace Game.Battle.EntityModel.Player;

public class PlayerBulletsWhistleUpdater : IUpdater
{
	private const float _radius = 1; //Field offset: 0x0
	private readonly CharactersShotsModel _charactersShotsModel; //Field offset: 0x10
	private readonly IMovementModel _movementModel; //Field offset: 0x18
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x20
	private readonly BattleCharacterConfig _config; //Field offset: 0x28
	private readonly Event _bulletWhistle; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private long _tickIndex; //Field offset: 0x40

	public PlayerBulletsWhistleUpdater(CharactersShotsModel charactersShotsModel, IMovementModel movementModel, CharacterCrouchModel crouchModel, BattleCharacterConfig config, GameObject soundEmitter, Event bulletWhistle) { }

	public override void Update() { }

}

