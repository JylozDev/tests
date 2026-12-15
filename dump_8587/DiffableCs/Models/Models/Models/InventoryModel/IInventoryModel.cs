namespace Models.Models.InventoryModel;

public interface IInventoryModel
{

	public InventoryCellsSizeDescription Description
	{
		 get { } //Length: 0
	}

	public int LinesCount
	{
		 get { } //Length: 0
	}

	public IInventorySlotsModel Slots
	{
		 get { } //Length: 0
	}

	public int TakeOnlyLinesCount
	{
		 get { } //Length: 0
	}

	public InventoryCellsSizeDescription get_Description() { }

	public int get_LinesCount() { }

	public IInventorySlotsModel get_Slots() { }

	public int get_TakeOnlyLinesCount() { }

	public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel) { }

}

