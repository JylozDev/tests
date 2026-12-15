namespace Game.Battle.Entities.Player.Weapon.Updaters;

public class PlayerOpticsWeaponViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public PlayerOpticsWeaponViewUpdater <>4__this; //Field offset: 0x10
		public CharacterClientModel clientModel; //Field offset: 0x18
		public SelectedWeaponModel selectedWeaponModel; //Field offset: 0x20
		public BattleCharacterEntityView playerView; //Field offset: 0x28
		public IDisposableContent<CharacterWeaponView> weaponViewContent; //Field offset: 0x30

		public <>c__DisplayClass7_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly CharacterClientModel _clientModel; //Field offset: 0x10
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly CharacterWeaponView _weaponView; //Field offset: 0x20
	private readonly AimSightsUiView _aimSightsUiView; //Field offset: 0x28
	private readonly Dictionary<AimModeDescription, WeaponAimViewDescription> _weaponAimDescriptions; //Field offset: 0x30
	private readonly IUpdater _updater; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40

	public PlayerOpticsWeaponViewUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenView battleScreenView, CharacterClientModel clientModel, BattleCharacterModel serverModel, BattleCharacterEntityView playerView, AimSightsUiView aimSightsUiView, CinemachineAimingCameraFollow cameraFollow, BattleWeaponSkinModificationDescription currentWeapon, WeaponDescription weaponDescription, WeaponViewDescription weaponViewDescription, WeaponViewDescriptions weaponViewDescriptions, SelectedWeaponModel selectedWeaponModel, IRegisterDisposable disposable) { }

	private bool IsVisible() { }

	public override void Update() { }

}

