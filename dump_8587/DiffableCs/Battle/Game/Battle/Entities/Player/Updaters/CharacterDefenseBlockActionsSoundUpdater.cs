namespace Game.Battle.Entities.Player.Updaters;

public class CharacterDefenseBlockActionsSoundUpdater : LODUpdater
{
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly BattleCharacterViewDescription _characterViewDescription; //Field offset: 0x28
	private bool _isInProcess; //Field offset: 0x30
	private Event _currentEvent; //Field offset: 0x38

	public CharacterDefenseBlockActionsSoundUpdater(BattleCharacterModel battleCharacterModel, GameObject soundEmitter, BattleCharacterViewDescription characterViewDescription, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopCurrentEvent() { }

}

