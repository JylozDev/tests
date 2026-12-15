namespace Models.Data;

public class PocketSlotData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<InventoryItemDescription> <Item>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <StackAmount>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<InventoryItemDescription> Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> StackAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PocketSlotData() { }

	[CompilerGenerated]
	public IPrimitiveData<InventoryItemDescription> get_Item() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_StackAmount() { }

}

