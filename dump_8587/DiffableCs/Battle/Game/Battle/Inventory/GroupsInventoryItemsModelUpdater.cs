namespace Game.Battle.Inventory;

public class GroupsInventoryItemsModelUpdater : IUpdater
{
	private readonly ChangedSlotsInventoryModel _changedSlotsModel; //Field offset: 0x10
	private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel; //Field offset: 0x18
	private InventoryItemDescription _currentItem; //Field offset: 0x20

	public GroupsInventoryItemsModelUpdater(ChangedSlotsInventoryModel changedSlotsModel, GroupsInventoryItemsModel groupsInventoryItemsModel) { }

	public override void Update() { }

}

