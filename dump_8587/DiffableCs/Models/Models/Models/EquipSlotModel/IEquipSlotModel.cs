namespace Models.Models.EquipSlotModel;

public interface IEquipSlotModel
{

	public EquipSlotDescription Description
	{
		 get { } //Length: 0
	}

	public IDurabilityModel DurabilityModel
	{
		 get { } //Length: 0
	}

	public bool IsBroken
	{
		 get { } //Length: 0
	}

	public IInventoryItemModel ItemModel
	{
		 get { } //Length: 0
	}

	public EquipSlotDescription get_Description() { }

	public IDurabilityModel get_DurabilityModel() { }

	public bool get_IsBroken() { }

	public IInventoryItemModel get_ItemModel() { }

}

