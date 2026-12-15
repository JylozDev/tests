namespace Game.Battle.EntityModel.BattleCharacter.Role;

public class CharacterCopScreamSoundUpdater : LODUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38

	public CharacterCopScreamSoundUpdater(BattleCharacterModel serverModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, INow now) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

