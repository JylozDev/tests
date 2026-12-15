namespace Game.Battle.Entities.BattleCharacter.Role.Updaters;

public class CharacterArrestBagSoundUpdater : LODUpdater
{
	private readonly CopInfoModel _copInfoModel; //Field offset: 0x18
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _soundEvent; //Field offset: 0x30
	private readonly Event _prolongedSoundEvent; //Field offset: 0x38
	private int _trigger; //Field offset: 0x40
	private bool _isProcessActive; //Field offset: 0x44

	public CharacterArrestBagSoundUpdater(CopInfoModel copInfoModel, ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, Event soundEvent, Event prolongedSoundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSounds() { }

}

