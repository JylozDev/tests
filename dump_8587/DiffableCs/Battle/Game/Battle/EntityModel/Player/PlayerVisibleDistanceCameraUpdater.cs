namespace Game.Battle.EntityModel.Player;

public class PlayerVisibleDistanceCameraUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public PlayerVisibleDistanceCameraUpdater <>4__this; //Field offset: 0x10
		public CharacterClientModel characterClientModel; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions; //Field offset: 0x20
	private readonly CharacterClientModel _characterClientModel; //Field offset: 0x28
	private readonly Transform _followTransform; //Field offset: 0x30
	private readonly IWeaponModel _weapon; //Field offset: 0x38
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x40
	private readonly Transform _followCameraCloseToGround; //Field offset: 0x48
	private readonly Transform _followCameraKnockout; //Field offset: 0x50
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x58
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x60
	private readonly UsableItemViewDescriptions _usableItemViewDescriptions; //Field offset: 0x68
	private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions; //Field offset: 0x70
	private readonly Camera _camera; //Field offset: 0x78
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x80
	private readonly Transform _playerWeaponParent; //Field offset: 0x88
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x90
	private bool _isHidden; //Field offset: 0x98

	public PlayerVisibleDistanceCameraUpdater(BattleCameraModel cameraModel, BattleCharacterModel battleCharacterModel, BattleCharacterEntityView view, Transform followTransform, PlayerCameraViewDescriptions playerCameraViewDescriptions, CharacterClientModel characterClientModel, IWeaponModel weapon, IBattleCharacterStateModel stateModel, IRegisterDisposable registerDisposable, WeaponViewDescriptions weaponViewDescriptions, Transform followCameraCloseToGround, Transform followCameraKnockout, ItemActionProcessModel itemActionProcessModel, SelectedItemModel selectedItemModel, UsableItemViewDescriptions usableItemViewDescriptions, ThrowableItemViewDescriptions throwableItemViewDescriptions, Camera camera) { }

	private bool IsHidden() { }

	public override void Update() { }

}

