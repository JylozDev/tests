namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogDecreaseSelectedChipModelUpdater : IUpdater
{
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel; //Field offset: 0x18

	public RouletteDialogDecreaseSelectedChipModelUpdater(RouletteDialogModel dialogModel, GroupsInventoryItemsModel groupsInventoryItemsModel) { }

	private bool IsSelectedChipEmptyOrInInventory() { }

	public override void Update() { }

}

