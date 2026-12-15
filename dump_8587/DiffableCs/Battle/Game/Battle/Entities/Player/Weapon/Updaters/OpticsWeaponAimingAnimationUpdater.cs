namespace Game.Battle.Entities.Player.Weapon.Updaters;

public class OpticsWeaponAimingAnimationUpdater : IUpdater
{
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x10
	private readonly CharacterFireModel _fireModel; //Field offset: 0x18
	private readonly PlayerWeaponAnimationView _view; //Field offset: 0x20

	public OpticsWeaponAimingAnimationUpdater(CharacterAimingModel aimingModel, CharacterFireModel fireModel, PlayerWeaponAnimationView view) { }

	public override void Update() { }

}

