namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class SelectedWeaponInCharacterHandsUpdater : IUpdater
{
	private const float _aimingPoseChangeSpeed = 10; //Field offset: 0x0
	private const int _male = 0; //Field offset: 0x0
	private const int _female = 1; //Field offset: 0x0
	private readonly BattleCharacterEntityView _entityView; //Field offset: 0x10
	private readonly CharacterWeaponView _weaponView; //Field offset: 0x18
	private readonly WeaponViewDescription _weaponViewDescription; //Field offset: 0x20
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x28
	private readonly CharacterClientModel _clientModel; //Field offset: 0x30
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x38
	private bool _canShowWeapon; //Field offset: 0x40
	private bool _areLimbsEnabled; //Field offset: 0x41
	private float _aimingWeight; //Field offset: 0x44

	public SelectedWeaponInCharacterHandsUpdater(BattleCharacterEntityView entityView, CharacterWeaponView weaponView, WeaponViewDescription weaponViewDescription, BattleCharacterModel serverModel, CharacterClientModel clientModel, BattleScreenView battleScreenView, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	private void ApplyAimingWeight() { }

	private void DiscardCharacterWithWeapon() { }

	private void EnableArmedPoseComponents(bool isArmedPoseEnabled) { }

	private SexIKSet GetIKSet() { }

	private void SetupCharacterWithWeapon() { }

	public override void Update() { }

	private void UpdateAimingPose() { }

}

