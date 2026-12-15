namespace Game.Battle.Entities.Player.Shoot.Updaters;

public class PlayerCameraShotAnimationUpdater : IUpdater
{
	private readonly CharacterFireModel _fireModel; //Field offset: 0x10
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x18
	private readonly AnimationIKView _cameraAnimation; //Field offset: 0x20
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x28
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x30

	public PlayerCameraShotAnimationUpdater(PlayerClientModel playerClientModel, BattleCharacterModel battleCharacterModel, AnimationIKView cameraAnimation, SelectedWeaponModel selectedWeaponModel) { }

	public override void Update() { }

}

