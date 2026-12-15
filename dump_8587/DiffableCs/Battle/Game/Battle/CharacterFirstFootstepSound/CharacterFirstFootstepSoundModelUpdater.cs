namespace Game.Battle.CharacterFirstFootstepSound;

public class CharacterFirstFootstepSoundModelUpdater : IUpdater
{
	private const float _distanceDelta = 0,001; //Field offset: 0x0
	private readonly CharacterFirstFootstepSoundModel _characterFootstepSoundModel; //Field offset: 0x10
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x18
	private readonly IPositionModel _positionModel; //Field offset: 0x20
	private readonly long _firstFootstepCooldown; //Field offset: 0x28
	private readonly INow _serverNow; //Field offset: 0x30
	private Vector3 _oldPosition; //Field offset: 0x38
	private long _cooldownEndTs; //Field offset: 0x48
	private bool _isMoving; //Field offset: 0x50

	public CharacterFirstFootstepSoundModelUpdater(CharacterFirstFootstepSoundModel characterFootstepSoundModel, BattleCharacterModel battleCharacterModel, INow serverNow, long firstFootstepCooldown, IPositionModel positionModel) { }

	private bool GetIsMoving(Vector3 position) { }

	public override void Update() { }

	private void UpdatePlayerFirstFootstepSoundModel(bool isMoving, long now) { }

}

