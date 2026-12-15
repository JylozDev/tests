namespace Models.Models.InventoryItemModel;

public class InventorySlotItemModel : IInventoryItemModel
{
	private readonly InventorySlotData _data; //Field offset: 0x10

	public override bool IsEmpty
	{
		 get { } //Length: 121
	}

	public override InventoryItemDescription Value
	{
		 get { } //Length: 109
		 set { } //Length: 12
	}

	public InventorySlotItemModel(InventorySlotData data) { }

	public override bool get_IsEmpty() { }

	public override InventoryItemDescription get_Value() { }

	public override void set_Value(InventoryItemDescription value) { }

}

