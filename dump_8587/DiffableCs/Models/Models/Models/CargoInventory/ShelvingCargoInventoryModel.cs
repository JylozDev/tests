namespace Models.Models.CargoInventory;

public class ShelvingCargoInventoryModel : CargoInventoryModel
{
	private readonly DescriptionModel<LocationShelvingDescription> _descriptionModel; //Field offset: 0x18

	public virtual int MaxSlotsCount
	{
		 get { } //Length: 7
	}

	public virtual int SlotsCount
	{
		 get { } //Length: 7
	}

	public ShelvingCargoInventoryModel(CargoInventoryData data, DescriptionModel<LocationShelvingDescription> descriptionModel) { }

	public virtual int get_MaxSlotsCount() { }

	public virtual int get_SlotsCount() { }

	private int GetSlotsCount() { }

}

