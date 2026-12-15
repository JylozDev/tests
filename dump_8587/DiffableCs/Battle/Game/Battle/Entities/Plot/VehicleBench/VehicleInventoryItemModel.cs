namespace Game.Battle.Entities.Plot.VehicleBench;

public class VehicleInventoryItemModel : IInventoryItemModel
{
	private readonly IVehicleBenchSlotModel _slotModel; //Field offset: 0x10

	public override bool IsEmpty
	{
		 get { } //Length: 83
	}

	public override InventoryItemDescription Value
	{
		 get { } //Length: 70
		 set { } //Length: 479
	}

	public VehicleInventoryItemModel(IVehicleBenchSlotModel slotModel) { }

	public override bool get_IsEmpty() { }

	public override InventoryItemDescription get_Value() { }

	public override void set_Value(InventoryItemDescription value) { }

}

