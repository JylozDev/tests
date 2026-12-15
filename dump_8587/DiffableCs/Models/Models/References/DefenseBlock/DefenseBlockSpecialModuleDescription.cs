namespace Models.References.DefenseBlock;

[BinarySerializable]
public class DefenseBlockSpecialModuleDescription : EnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<DefenseBlockSpecialModuleTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x28

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockSpecialModuleTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<DefenseBlockSpecialModuleTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockSpecialModuleDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<DefenseBlockSpecialModuleTypeDescription> typeFunc) { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public DefenseBlockSpecialModuleTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<DefenseBlockSpecialModuleTypeDescription> get_TypeFunc() { }

	public InventoryItemDescription GetItem() { }

}

