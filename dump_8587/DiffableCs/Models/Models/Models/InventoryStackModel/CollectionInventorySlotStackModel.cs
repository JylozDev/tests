namespace Models.Models.InventoryStackModel;

public class CollectionInventorySlotStackModel : IInventoryStackModel
{
	private readonly InventorySlotData _data; //Field offset: 0x10

	public override int Value
	{
		 get { } //Length: 179
		 set { } //Length: 12
	}

	public CollectionInventorySlotStackModel(InventorySlotData data) { }

	public override int get_Value() { }

	public override void set_Value(int value) { }

}

