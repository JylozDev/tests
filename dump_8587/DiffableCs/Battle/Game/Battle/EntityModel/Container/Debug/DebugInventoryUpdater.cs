namespace Game.Battle.EntityModel.Container.Debug;

public class DebugInventoryUpdater : IUpdater
{
	private readonly int _id; //Field offset: 0x10
	private readonly IInventorySlotsModel _inventorySlots; //Field offset: 0x18
	private readonly IPositionModel _positionModel; //Field offset: 0x20

	public DebugInventoryUpdater(int id, IInventorySlotsModel inventorySlots, IPositionModel positionModel, GameObject parentGO) { }

	private void DrawInventory() { }

	public override void Update() { }

}

