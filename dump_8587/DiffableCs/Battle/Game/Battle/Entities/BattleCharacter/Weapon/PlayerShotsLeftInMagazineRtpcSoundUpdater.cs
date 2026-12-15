namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class PlayerShotsLeftInMagazineRtpcSoundUpdater : IUpdater
{
	private readonly RTPC _bulletsLeft; //Field offset: 0x10
	private readonly WeaponMagazineModel _weaponMagazine; //Field offset: 0x18
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x20
	private readonly GameObject _emitter; //Field offset: 0x28
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x30
	private int _oldAmmo; //Field offset: 0x38
	private WeaponDescription _weaponDescription; //Field offset: 0x40

	public PlayerShotsLeftInMagazineRtpcSoundUpdater(WeaponViewDescriptions viewDescriptions, WeaponMagazineModel weaponMagazine, SelectedItemModel selectedItemModel, GameObject emitter, SelectedWeaponModel selectedWeaponModel) { }

	public override void Update() { }

}

