namespace Game.Battle.Entities.Player.Updaters;

public class PlayerRendersVisibleViewUpdater : IUpdater
{
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x10
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x18
	private readonly RendersVisibleView _rendersVisibleView; //Field offset: 0x20
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x28
	private CharacterWeaponView _characterWeaponView; //Field offset: 0x30
	private Nullable<Mode> _renderVisibleMode; //Field offset: 0x38

	public PlayerRendersVisibleViewUpdater(PlayerEntityModel playerEntityModel, SelectedWeaponModel selectedWeaponModel, RendersVisibleView rendersVisibleView, WeaponViewDescriptions weaponViewDescriptions) { }

	public override void Update() { }

}

