namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class PlayerShotSoundUpdater : IUpdater
{
	private readonly CharacterFireModel _fireModel; //Field offset: 0x10
	private readonly IWeaponModel _weaponModel; //Field offset: 0x18
	private readonly IEquipAmmoModel _equipAmmoModel; //Field offset: 0x20
	private readonly SelectedQuickSlotModel _selectedQuickSlotModel; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly Event _startEvent; //Field offset: 0x38
	private readonly Event _stopImmediatelyEvent; //Field offset: 0x40
	private readonly Event _stopEvent; //Field offset: 0x48
	private readonly TimeModel _timeModel; //Field offset: 0x50
	private readonly FireModel _serverFireModel; //Field offset: 0x58
	private readonly PlayerClientModel _playerClientModel; //Field offset: 0x60
	private readonly ShotIntentionModel _shotIntentionModel; //Field offset: 0x68
	private readonly ShotParamsModel _automaticShotParamsModel; //Field offset: 0x70
	private readonly ShotParamsModel _singleShotParamsModel; //Field offset: 0x78
	private WeaponDescription _weaponDescription; //Field offset: 0x80
	private bool _isFiring; //Field offset: 0x88

	public PlayerShotSoundUpdater(CharacterFireModel fireModel, IWeaponModel weaponModel, IEquipAmmoModel equipAmmoModel, SelectedQuickSlotModel selectedQuickSlotModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, TimeModel timeModel, FireModel serverFireModel, BattleModel battleModel, PlayerClientModel playerClientModel) { }

	private bool ShotParamsIsSet() { }

	private void StartFiring() { }

	private void StopFiring() { }

	private void StopFiringImmediately() { }

	public override void Update() { }

}

