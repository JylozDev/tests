namespace Models.References.Inventory;

public class InventoryComputedConfig
{
	[CompilerGenerated]
	private readonly ReadOnlyEnum<InventorySlotDescription> <ServerLargestInventorySlots>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxInventoryLineCount>k__BackingField; //Field offset: 0x18

	public int MaxInventoryLineCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ReadOnlyEnum<InventorySlotDescription> ServerLargestInventorySlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryComputedConfig(References references) { }

	[CompilerGenerated]
	public int get_MaxInventoryLineCount() { }

	[CompilerGenerated]
	public ReadOnlyEnum<InventorySlotDescription> get_ServerLargestInventorySlots() { }

}

