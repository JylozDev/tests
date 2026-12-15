namespace Models.References.Inventory;

public class SlotSourceDescription : EnumItem
{
	private static readonly Enum<SlotSourceDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SlotSourceDescription <Inventory>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly SlotSourceDescription <Equip>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly SlotSourceDescription <Pocket>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly SlotSourceDescription <ExternalInventory>k__BackingField; //Field offset: 0x20

	public static ReadOnlyEnum<SlotSourceDescription> Enum
	{
		 get { } //Length: 78
	}

	public static SlotSourceDescription Equip
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static SlotSourceDescription ExternalInventory
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static SlotSourceDescription Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static SlotSourceDescription Pocket
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static SlotSourceDescription() { }

	private SlotSourceDescription(string id) { }

	public static ReadOnlyEnum<SlotSourceDescription> get_Enum() { }

	[CompilerGenerated]
	public static SlotSourceDescription get_Equip() { }

	[CompilerGenerated]
	public static SlotSourceDescription get_ExternalInventory() { }

	[CompilerGenerated]
	public static SlotSourceDescription get_Inventory() { }

	[CompilerGenerated]
	public static SlotSourceDescription get_Pocket() { }

}

