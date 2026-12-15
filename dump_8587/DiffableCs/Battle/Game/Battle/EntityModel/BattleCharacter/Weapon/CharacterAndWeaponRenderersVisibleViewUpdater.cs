namespace Game.Battle.EntityModel.BattleCharacter.Weapon;

public class CharacterAndWeaponRenderersVisibleViewUpdater : IUpdater
{
	private readonly CharacterClientModel _clientModel; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly RendersVisibleView _rendersVisibleView; //Field offset: 0x28
	private CharacterWeaponView _characterWeaponView; //Field offset: 0x30
	private Mode _renderVisibleMode; //Field offset: 0x38

	public CharacterAndWeaponRenderersVisibleViewUpdater(CharacterClientModel clientModel, IBattleCharacterStateModel stateModel, SelectedWeaponModel selectedWeaponModel, RendersVisibleView rendersVisibleView) { }

	public override void Update() { }

}

