namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterCrouchSoundUpdater : LODUpdater
{
	private readonly CrouchModel _crouchModel; //Field offset: 0x18
	private readonly Event _soundEvent; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private bool _isInCrouchState; //Field offset: 0x30

	public CharacterCrouchSoundUpdater(CrouchModel crouchModel, GameObject soundEmitter, Event soundEvent) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

