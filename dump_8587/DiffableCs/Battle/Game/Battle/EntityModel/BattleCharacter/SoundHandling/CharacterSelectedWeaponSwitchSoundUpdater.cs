namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling;

public class CharacterSelectedWeaponSwitchSoundUpdater : IUpdater
{
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x10
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly List<SoundEventView> _characterSoundEventViews; //Field offset: 0x28
	private WeaponDescription _oldSelectedWeapon; //Field offset: 0x30
	private Switch _weaponSwitch; //Field offset: 0x38

	public CharacterSelectedWeaponSwitchSoundUpdater(SelectedItemModel selectedItemModel, WeaponViewDescriptions weaponViewDescriptions, GameObject soundEmitter) { }

	private WeaponDescription GetSelectedWeapon() { }

	public override void Update() { }

	private void UpdateWeaponSwitch() { }

}

