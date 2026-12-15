namespace Models.Models.CumulativePointsModel;

public class CumulativePointsModel : ICumulativePointsModel
{
	private readonly InventorySlotData _data; //Field offset: 0x10
	private readonly IInventoryItemModel _itemModel; //Field offset: 0x18

	public override int Value
	{
		 get { } //Length: 283
		 set { } //Length: 218
	}

	public CumulativePointsModel(InventorySlotData data, IInventoryItemModel itemModel) { }

	public override int get_Value() { }

	public override void set_Value(int value) { }

}

