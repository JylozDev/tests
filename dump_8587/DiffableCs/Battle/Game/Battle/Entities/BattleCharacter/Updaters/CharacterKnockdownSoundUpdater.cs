namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterKnockdownSoundUpdater : LODUpdater
{
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly BattleCharacterViewDescription _characterViewDescription; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private bool _isKnocked; //Field offset: 0x40

	public CharacterKnockdownSoundUpdater(KnockdownModel knockdownModel, IBattleCharacterStateModel stateModel, INow now, BattleCharacterViewDescription characterViewDescription, GameObject soundEmitter) { }

	private bool GetIsKnocked() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

