namespace Models.Data.Vehicle;

public class VehicleSlotTrunkInventoriesItemsCountData : CompositeData
{
	private readonly IPrimitiveData<Int32> _inventoryItemsCount; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _cargoInventoryItemsCount; //Field offset: 0x28

	public int CargoInventoryItemsCount
	{
		 get { } //Length: 70
		 set { } //Length: 87
	}

	public int InventoryItemsCount
	{
		 get { } //Length: 70
		 set { } //Length: 87
	}

	public VehicleSlotTrunkInventoriesItemsCountData(VehicleTrunkDescription vehicleTrunkDescription) { }

	public int get_CargoInventoryItemsCount() { }

	public int get_InventoryItemsCount() { }

	public void set_CargoInventoryItemsCount(int value) { }

	public void set_InventoryItemsCount(int value) { }

}

