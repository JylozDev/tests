namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling;

public class CharacterSwitchSoundUpdater : LODUpdater
{
	private readonly CharacterRelativeVelocityModel _velocityModel; //Field offset: 0x18
	private readonly SetMovementModel _setMovement; //Field offset: 0x20
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly IPrimitiveModel<Boolean> _isSprintingModel; //Field offset: 0x38
	private readonly CrouchModel _crouchModel; //Field offset: 0x40
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x48
	private readonly GameObject _footstepSoundEmitter; //Field offset: 0x50
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x58
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x60
	private readonly WorldWaterZonesClientModel _waterZonesModel; //Field offset: 0x68
	private readonly bool _hasWaterZones; //Field offset: 0x70
	private Switch _moveTypeSwitch; //Field offset: 0x78
	private byte _surfaceType; //Field offset: 0x80

	public CharacterSwitchSoundUpdater(CharacterClientModel clientModel, BattleCharacterModel serverModel, GameObject soundEmitter, GameObject footstepSoundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, WorldWaterZonesClientModel waterZonesModel, bool hasWaterZones) { }

	private Switch GetMoveTypeSwitch() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void SetSwitchInSoundEmitter(byte surfaceType) { }

}

