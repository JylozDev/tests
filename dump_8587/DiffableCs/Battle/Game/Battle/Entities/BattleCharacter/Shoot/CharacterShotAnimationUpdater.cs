namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class CharacterShotAnimationUpdater : LODUpdater
{
	private readonly CharacterFireModel _fireModel; //Field offset: 0x18
	private readonly CharacterWithWeaponAnimationView _weaponAnimationView; //Field offset: 0x20
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x28
	private float _nextShotCooldown; //Field offset: 0x30

	public CharacterShotAnimationUpdater(CharacterClientModel characterClientModel, CharacterWithWeaponAnimationView weaponAnimationView, SelectedWeaponModel selectedWeaponModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateBursting() { }

	private void UpdateSingle() { }

}

