namespace Models.References.Input;

public class InventoryItemInputDescription : EnumItem
{
	private static readonly Enum<InventoryItemInputDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly InventoryItemInputDescription <StartUse>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly InventoryItemInputDescription <StopUse>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<InventoryItemInputDescription> Enum
	{
		 get { } //Length: 78
	}

	public static InventoryItemInputDescription StartUse
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static InventoryItemInputDescription StopUse
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static InventoryItemInputDescription() { }

	private InventoryItemInputDescription(string id) { }

	public static ReadOnlyEnum<InventoryItemInputDescription> get_Enum() { }

	[CompilerGenerated]
	public static InventoryItemInputDescription get_StartUse() { }

	[CompilerGenerated]
	public static InventoryItemInputDescription get_StopUse() { }

}

