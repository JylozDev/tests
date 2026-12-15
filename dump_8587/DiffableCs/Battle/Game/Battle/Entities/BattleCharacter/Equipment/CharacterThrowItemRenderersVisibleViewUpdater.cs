namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterThrowItemRenderersVisibleViewUpdater : LODUpdater
{
	private readonly CharacterClientModel _client; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly ThrowItemViewModel _throwItemViewModel; //Field offset: 0x28
	private Mode _state; //Field offset: 0x30
	private ThrowableItemDescription _throwableItem; //Field offset: 0x38

	public CharacterThrowItemRenderersVisibleViewUpdater(CharacterClientModel client, IBattleCharacterStateModel stateModel, ThrowItemViewModel throwItemViewModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

