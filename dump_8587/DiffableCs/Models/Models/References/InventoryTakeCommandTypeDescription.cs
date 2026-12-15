namespace Models.References;

public class InventoryTakeCommandTypeDescription : EnumItem
{
	private static readonly Enum<InventoryTakeCommandTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly InventoryTakeCommandTypeDescription <Inventory>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly InventoryTakeCommandTypeDescription <Equip>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly InventoryTakeCommandTypeDescription <Pocket>k__BackingField; //Field offset: 0x18

	public static ReadOnlyEnum<InventoryTakeCommandTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static InventoryTakeCommandTypeDescription Equip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static InventoryTakeCommandTypeDescription Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static InventoryTakeCommandTypeDescription Pocket
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static InventoryTakeCommandTypeDescription() { }

	private InventoryTakeCommandTypeDescription(string id) { }

	public static ReadOnlyEnum<InventoryTakeCommandTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static InventoryTakeCommandTypeDescription get_Equip() { }

	[CompilerGenerated]
	public static InventoryTakeCommandTypeDescription get_Inventory() { }

	[CompilerGenerated]
	public static InventoryTakeCommandTypeDescription get_Pocket() { }

}

