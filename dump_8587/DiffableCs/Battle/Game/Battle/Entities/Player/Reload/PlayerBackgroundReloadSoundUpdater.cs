namespace Game.Battle.Entities.Player.Reload;

public class PlayerBackgroundReloadSoundUpdater : IUpdater
{
	private readonly CharacterReloadingModel _reloading; //Field offset: 0x10
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly WeaponReloadModel _reloadModel; //Field offset: 0x28
	private bool _isReloading; //Field offset: 0x30
	private WeaponDescription _lastWeapon; //Field offset: 0x38
	private long _endTs; //Field offset: 0x40

	public PlayerBackgroundReloadSoundUpdater(CharacterReloadingModel reloading, WeaponReloadModel reloadModel, WeaponViewDescriptions weaponViewDescriptions, GameObject soundEmitter) { }

	public override void Update() { }

}

