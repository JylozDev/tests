namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class CharacterWeaponIKUpdater : LODUpdater
{
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x18
	private readonly LimbIKView _rightHandIK; //Field offset: 0x20
	private readonly LimbIKView _leftHandIK; //Field offset: 0x28
	private readonly PoseIKView _armedPose; //Field offset: 0x30
	private readonly PoseIKView _leftElbowPose; //Field offset: 0x38
	private readonly PoseIKView _leftWristPose; //Field offset: 0x40
	private readonly IWeightedImpact _magazineView; //Field offset: 0x48

	public CharacterWeaponIKUpdater(CharacterWithWeaponAnimationView withWeaponAnimationView, SelectedWeaponModel selectedWeaponModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

