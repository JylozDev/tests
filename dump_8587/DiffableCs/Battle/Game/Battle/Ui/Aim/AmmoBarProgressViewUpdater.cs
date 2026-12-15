namespace Game.Battle.Ui.Aim;

public class AmmoBarProgressViewUpdater : IUpdater
{
	private readonly SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x10
	private readonly PlayerClientModel _clientModel; //Field offset: 0x18
	private readonly AmmoBarView _view; //Field offset: 0x20

	public AmmoBarProgressViewUpdater(BattleCharacterModel serverModel, PlayerClientModel clientModel, AmmoBarView view, WeaponViewDescriptions weaponViewDescriptions) { }

	public override void Update() { }

}

