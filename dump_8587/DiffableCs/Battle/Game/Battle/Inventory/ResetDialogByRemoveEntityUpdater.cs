namespace Game.Battle.Inventory;

public class ResetDialogByRemoveEntityUpdater : IUpdater
{
	private readonly PlayerContextMenuModel _menuModel; //Field offset: 0x10
	private readonly ClientCharacterSlotsModel _slotsModel; //Field offset: 0x18

	public ResetDialogByRemoveEntityUpdater(PlayerContextMenuModel menuModel, ClientCharacterSlotsModel slotsModel) { }

	public override void Update() { }

}

