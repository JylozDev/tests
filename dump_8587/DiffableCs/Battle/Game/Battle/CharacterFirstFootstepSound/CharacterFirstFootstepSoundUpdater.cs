namespace Game.Battle.CharacterFirstFootstepSound;

public class CharacterFirstFootstepSoundUpdater : LODUpdater
{
	private readonly CharacterFirstFootstepSoundModel _characterFirstFootstepSoundModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _battleCharacterStateModel; //Field offset: 0x20
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly Event _footstepEvent; //Field offset: 0x38
	private bool _isPlaying; //Field offset: 0x40

	public CharacterFirstFootstepSoundUpdater(CharacterFirstFootstepSoundModel characterFirstFootstepSoundModel, BattleCharacterModel battleCharacterModel, CharacterFootstepsEventView characterFootstepsEventView) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

