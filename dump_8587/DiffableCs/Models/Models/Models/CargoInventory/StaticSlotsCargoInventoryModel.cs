namespace Models.Models.CargoInventory;

public class StaticSlotsCargoInventoryModel : CargoInventoryModel
{
	private readonly int _slotsCount; //Field offset: 0x18

	public virtual int MaxSlotsCount
	{
		 get { } //Length: 4
	}

	public virtual int SlotsCount
	{
		 get { } //Length: 4
	}

	public StaticSlotsCargoInventoryModel(CargoInventoryData data, CargoInventoryDescription description) { }

	public StaticSlotsCargoInventoryModel(CargoInventoryData data, int slotsCount) { }

	public virtual int get_MaxSlotsCount() { }

	public virtual int get_SlotsCount() { }

}

