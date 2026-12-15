namespace Models.Data;

public class ItemToSendData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<InventoryItemDescription> <Item>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Amount>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> Amount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<InventoryItemDescription> Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ItemToSendData(int maxAmount) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Amount() { }

	[CompilerGenerated]
	public IPrimitiveData<InventoryItemDescription> get_Item() { }

}

