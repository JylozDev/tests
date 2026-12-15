namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters;

public class CharacterReloadSoundUpdater : LODUpdater
{
	private readonly CharacterReloadingModel _reloadingModel; //Field offset: 0x18
	private readonly AnimationStateAssistant _stateAssistant; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _castEvent; //Field offset: 0x30
	private readonly Event _postCastEvent; //Field offset: 0x38
	private bool _isReloading; //Field offset: 0x40
	private int _oldCastIndex; //Field offset: 0x44

	public CharacterReloadSoundUpdater(CharacterReloadingModel reloadingModel, BattleCharacterEntityView characterView, BattleCharacterViewDescription characterViewDescription, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void ReloadCast() { }

	private void ReloadPostCast() { }

	private void StopEvents() { }

}

