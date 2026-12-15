namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class CharacterIdleWeaponAnimationUpdater : LODUpdater
{
	private readonly AnimationIKView _idleAnimation; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly ArmedModel _armedModel; //Field offset: 0x28
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x30
	private readonly CharacterReloadingModel _reloading; //Field offset: 0x38
	private readonly MeleeAttackModel _meleeAttack; //Field offset: 0x40
	private readonly BreakColliderModel _breakCollider; //Field offset: 0x48
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x50
	private readonly EmotionModel _emotionModel; //Field offset: 0x58
	private readonly AnimationStateAssistant _animStateAssistant; //Field offset: 0x60

	public CharacterIdleWeaponAnimationUpdater(AnimationIKView idleAnimation, SelectedWeaponModel selectedWeaponModel, BattleCharacterModel battleCharacterModel, CharacterClientModel characterClientModel, AnimationStateAssistant animStateAssistant) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool ValidateMeleeAttack() { }

	private bool ValidateReloadingState() { }

	private bool ValidateTakingState() { }

}

