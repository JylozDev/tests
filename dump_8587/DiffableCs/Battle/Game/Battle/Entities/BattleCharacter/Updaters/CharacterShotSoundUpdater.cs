namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterShotSoundUpdater : IUpdater
{
	private readonly CharacterFireModel _fireModel; //Field offset: 0x10
	private readonly IWeaponModel _weaponModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _startEvent; //Field offset: 0x28
	private readonly Event _stopEvent; //Field offset: 0x30
	private WeaponDescription _weaponDescription; //Field offset: 0x38
	private bool _isFiring; //Field offset: 0x40

	public CharacterShotSoundUpdater(CharacterFireModel fireModel, IWeaponModel weaponModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription) { }

	private void StartFiring() { }

	private void StopFiring() { }

	public override void Update() { }

}

