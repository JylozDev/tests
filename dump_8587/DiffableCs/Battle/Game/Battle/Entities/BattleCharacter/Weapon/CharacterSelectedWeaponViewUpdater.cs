namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class CharacterSelectedWeaponViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public CharacterSelectedWeaponViewUpdater <>4__this; //Field offset: 0x10
		public CharacterWeaponView view; //Field offset: 0x18
		public IDisposableContent<CharacterWeaponView> viewContent; //Field offset: 0x20

		public <>c__DisplayClass25_0() { }

		internal void <Update>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public CharacterWeaponView view; //Field offset: 0x10
		public CharacterSelectedWeaponViewUpdater <>4__this; //Field offset: 0x18
		public IDisposableContent<ParticleSystem> muzzleFlashContent; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal void <SetupWeapon>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_1
	{
		public string originalName; //Field offset: 0x10
		public <>c__DisplayClass26_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass26_1() { }

		internal void <SetupWeapon>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_2
	{
		public IDisposableContent<ParticleSystem> muzzleSparkContent; //Field offset: 0x10

		public <>c__DisplayClass26_2() { }

		internal void <SetupWeapon>b__2() { }

	}

	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly long _publicId; //Field offset: 0x20
	private readonly BattleScreenContent _content; //Field offset: 0x28
	private readonly BattleCharacterEntityView _entityView; //Field offset: 0x30
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x38
	private readonly CharacterClientModel _clientModel; //Field offset: 0x40
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x48
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x50
	private readonly ParticleCollection _particleCollection; //Field offset: 0x58
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x60
	private readonly PublicIdModel _globalModelPublicIdModel; //Field offset: 0x68
	private readonly AimSightsUiView _aimSightsUiView; //Field offset: 0x70
	private readonly CinemachineAimingCameraFollow _armedAimingCameraFollow; //Field offset: 0x78
	private readonly ParticleSpawner _particleSpawner; //Field offset: 0x80
	private readonly ParticleSpawnerLate _particleSpawnerLate; //Field offset: 0x88
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x90
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x98
	private IUpdater _updater; //Field offset: 0xA0
	private IRegisterDisposable _disposable; //Field offset: 0xA8
	private bool _isLoading; //Field offset: 0xB0
	private BattleWeaponSkinModificationDescription _oldWeapon; //Field offset: 0xB8

	public CharacterSelectedWeaponViewUpdater(BattleModel battleModel, GlobalModel globalModel, long publicId, BattleScreenContent content, BattleCharacterEntityView entityView, BattleScreenView battleScreenView, IRegisterDisposable characterDisposable, CharacterClientModel clientModel, BattleCharacterModel serverModel, SelectedWeaponModel selectedWeaponModel, ParticleCollection particleCollection, BattleCharacterViewDescription battleCharacterViewDescription, PublicIdModel globalModelPublicIdModel, AimSightsUiView aimSightsUiView, CinemachineAimingCameraFollow armedAimingCameraFollow) { }

	[CompilerGenerated]
	private void <.ctor>b__22_0() { }

	private BattleWeaponSkinModificationDescription GetCurrentWeapon(out WeaponSkinDescription skin) { }

	private WeaponDescription GetWeaponDescriptionBySkin(BattleWeaponSkinModificationDescription modification) { }

	private WeaponViewDescription GetWeaponViewDescriptionBySkin(BattleWeaponSkinModificationDescription modification) { }

	private bool IsLoaded(BattleWeaponSkinModificationDescription skin) { }

	private bool NeedFirstPersonWeapon(WeaponViewDescription weaponViewDescription) { }

	private void SetupWeapon(CharacterWeaponView view, WeaponSkinDescription currentSkin, BattleWeaponSkinModificationDescription currentWeapon, WeaponDescription weapon, WeaponViewDescription weaponViewDescription) { }

	public override void Update() { }

	private void UpdateAnimatorBounds(CharacterWeaponView weaponView) { }

}

