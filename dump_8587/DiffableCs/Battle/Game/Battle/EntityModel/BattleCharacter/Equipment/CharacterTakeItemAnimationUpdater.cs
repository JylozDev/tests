namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class CharacterTakeItemAnimationUpdater : LODUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x28
	private State _oldState; //Field offset: 0x30
	private InventoryItemDescription _oldItem; //Field offset: 0x38

	public CharacterTakeItemAnimationUpdater(CharacterAnimationView animationView, SelectedItemModel selectedItemModel, IBattleCharacterStateModel stateModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

