namespace Models.Data;

public class EquipSlotData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<InventoryItemDescription> <Item>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Durability>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> Durability
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<InventoryItemDescription> Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EquipSlotData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Durability() { }

	[CompilerGenerated]
	public IPrimitiveData<InventoryItemDescription> get_Item() { }

}

