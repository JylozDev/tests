namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class CharactersWeaponReloadingAnimationUpdater : LODUpdater
{
	private const float _eps = 0,1; //Field offset: 0x0
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20

	public CharactersWeaponReloadingAnimationUpdater(AnimationStateAssistant animationStateAssistant, SelectedWeaponModel selectedWeaponModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

