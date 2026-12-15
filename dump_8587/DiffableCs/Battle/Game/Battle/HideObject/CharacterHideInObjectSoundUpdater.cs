namespace Game.Battle.HideObject;

public class CharacterHideInObjectSoundUpdater : LODUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly HideObjectViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly LocationDescription _location; //Field offset: 0x30
	private HideObjectViewDescription _currentDescription; //Field offset: 0x38
	private bool _isInProcess; //Field offset: 0x40

	public CharacterHideInObjectSoundUpdater(BattleCharacterModel serverModel, HideObjectViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, GameObject soundEmitter, LocationDescription location) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void OnDispose() { }

	private void UpdateSounds(HideObjectViewDescription currentDescription, bool isInProcess) { }

}

