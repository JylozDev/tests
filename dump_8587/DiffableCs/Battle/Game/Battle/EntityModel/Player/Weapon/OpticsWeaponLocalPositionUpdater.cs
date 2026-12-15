namespace Game.Battle.EntityModel.Player.Weapon;

public class OpticsWeaponLocalPositionUpdater : IUpdater
{
	private readonly CharacterWeaponView _view; //Field offset: 0x10
	private readonly Transform _transform; //Field offset: 0x18

	public OpticsWeaponLocalPositionUpdater(CharacterWeaponView view) { }

	public override void Update() { }

}

