namespace Models.Models.InventoryStackModel;

public class PocketSlotStackModel : IInventoryStackModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10

	public override int Value
	{
		 get { } //Length: 70
		 set { } //Length: 87
	}

	public PocketSlotStackModel(IPrimitiveData<Int32> data) { }

	public override int get_Value() { }

	public override void set_Value(int value) { }

}

