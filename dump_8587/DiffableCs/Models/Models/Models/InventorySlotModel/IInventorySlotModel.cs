namespace Models.Models.InventorySlotModel;

public interface IInventorySlotModel
{

	public IAmmoModel AmmoModel
	{
		 get { } //Length: 0
	}

	public ICumulativePointsModel CumulativePointsModel
	{
		 get { } //Length: 0
	}

	public InventorySlotDescription Description
	{
		 get { } //Length: 0
	}

	public IDurabilityModel DurabilityModel
	{
		 get { } //Length: 0
	}

	public IInventoryItemModel ItemModel
	{
		 get { } //Length: 0
	}

	public IInventoryStackModel StackModel
	{
		 get { } //Length: 0
	}

	public IAmmoModel get_AmmoModel() { }

	public ICumulativePointsModel get_CumulativePointsModel() { }

	public InventorySlotDescription get_Description() { }

	public IDurabilityModel get_DurabilityModel() { }

	public IInventoryItemModel get_ItemModel() { }

	public IInventoryStackModel get_StackModel() { }

	public void Set(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public void Unset() { }

}

