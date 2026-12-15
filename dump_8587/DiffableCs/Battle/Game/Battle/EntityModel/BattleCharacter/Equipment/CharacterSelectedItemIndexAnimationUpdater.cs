namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class CharacterSelectedItemIndexAnimationUpdater : LODUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly InventoryItemViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x28
	private InventoryItemDescription _item; //Field offset: 0x30

	public CharacterSelectedItemIndexAnimationUpdater(CharacterAnimationView animationView, InventoryItemViewDescriptions viewDescriptions, SelectedItemModel selectedItemModel) { }

	private int GetIndex(InventoryItemDescription item) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

