namespace Game.Battle.Entities.Player.Updaters;

public class CharacterTakeCashSoundUpdater : LODUpdater
{
	private readonly ProlongedInteractionModel _takeCashModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private readonly Event _finishSoundEvent; //Field offset: 0x30
	private bool _isInProcess; //Field offset: 0x38

	public CharacterTakeCashSoundUpdater(ProlongedInteractionModel takeCashModel, GameObject soundEmitter, Event soundEvent, Event finishSoundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

