namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterItemWasThrownAnimationUpdater : LODUpdater
{
	private readonly ItemActionProcessModel _itemActionProcess; //Field offset: 0x18
	private readonly CharacterAnimationView _animationView; //Field offset: 0x20
	private int _state; //Field offset: 0x28

	public CharacterItemWasThrownAnimationUpdater(ItemActionProcessModel itemActionProcess, CharacterAnimationView animationView) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

