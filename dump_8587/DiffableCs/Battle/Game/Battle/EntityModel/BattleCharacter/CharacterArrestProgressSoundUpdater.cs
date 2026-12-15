namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterArrestProgressSoundUpdater : LODUpdater
{
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public CharacterArrestProgressSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

