namespace Models.Models.InventoryModel;

public class StaticLinesCountInventoryModel : InventoryModel
{

	public virtual int LinesCount
	{
		 get { } //Length: 26
	}

	public StaticLinesCountInventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription) { }

	public virtual int get_LinesCount() { }

}

