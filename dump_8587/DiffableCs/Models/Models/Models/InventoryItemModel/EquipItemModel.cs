namespace Models.Models.InventoryItemModel;

public class EquipItemModel : IInventoryItemModel
{
	private readonly IPrimitiveData<InventoryItemDescription> _data; //Field offset: 0x10

	public override bool IsEmpty
	{
		 get { } //Length: 83
	}

	public override InventoryItemDescription Value
	{
		 get { } //Length: 70
		 set { } //Length: 88
	}

	public EquipItemModel(IPrimitiveData<InventoryItemDescription> data) { }

	public override bool get_IsEmpty() { }

	public override InventoryItemDescription get_Value() { }

	public override void set_Value(InventoryItemDescription value) { }

}

