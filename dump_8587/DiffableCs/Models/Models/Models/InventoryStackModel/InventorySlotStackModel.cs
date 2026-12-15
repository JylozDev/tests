namespace Models.Models.InventoryStackModel;

public class InventorySlotStackModel : IInventoryStackModel
{
	private readonly InventorySlotData _data; //Field offset: 0x10
	private readonly IInventoryItemModel _itemModel; //Field offset: 0x18

	public override int Value
	{
		 get { } //Length: 278
		 set { } //Length: 210
	}

	public InventorySlotStackModel(InventorySlotData data, IInventoryItemModel itemModel) { }

	public override int get_Value() { }

	public override void set_Value(int value) { }

}

