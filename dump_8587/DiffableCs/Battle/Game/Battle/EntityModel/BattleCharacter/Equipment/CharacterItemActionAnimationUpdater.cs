namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class CharacterItemActionAnimationUpdater : LODUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x20
	private readonly CharacterUseItemModel _useItemModel; //Field offset: 0x28
	private bool _isInCast; //Field offset: 0x30

	public CharacterItemActionAnimationUpdater(CharacterAnimationView animationView, ItemActionProcessModel itemActionProcessModel, CharacterUseItemModel useItemModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

