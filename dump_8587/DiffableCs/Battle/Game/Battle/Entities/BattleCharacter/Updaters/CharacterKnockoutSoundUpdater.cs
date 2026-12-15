namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterKnockoutSoundUpdater : LODUpdater
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly Event _soundEvent; //Field offset: 0x20
	private readonly GameObject _objectEventView; //Field offset: 0x28
	private BattleCharacterState _state; //Field offset: 0x30

	public CharacterKnockoutSoundUpdater(IBattleCharacterStateModel stateModel, GameObject objectEventView, Event soundEvent) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

