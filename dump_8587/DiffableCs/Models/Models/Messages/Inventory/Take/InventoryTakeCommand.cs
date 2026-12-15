namespace Models.Messages.Inventory.Take;

public class InventoryTakeCommand
{
	[CompilerGenerated]
	private readonly int <EntityIdIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InventoryTakeCommandTypeDescription <Type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventorySlotDescription <FromSlot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <ToSlotIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x2C

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int EntityIdIndex
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public InventorySlotDescription FromSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ToSlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryTakeCommandTypeDescription Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryTakeCommand(int entityIdIndex, InventoryTakeCommandTypeDescription type, InventorySlotDescription fromSlot, int toSlotIndex, int count) { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public int get_EntityIdIndex() { }

	[CompilerGenerated]
	public InventorySlotDescription get_FromSlot() { }

	[CompilerGenerated]
	public int get_ToSlotIndex() { }

	[CompilerGenerated]
	public InventoryTakeCommandTypeDescription get_Type() { }

}

