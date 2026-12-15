namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryCellsSizeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <LineLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <LinesCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <IsClient>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReadOnlyEnum<InventorySlotDescription> <Slots>k__BackingField; //Field offset: 0x30

	public bool IsClient
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int LineLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int LinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ReadOnlyEnum<InventorySlotDescription> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryCellsSizeDescription(string id, int index, int lineLength, int linesCount, bool isClient) { }

	public int CoordinatesToIndex(int x, int y) { }

	[CompilerGenerated]
	public bool get_IsClient() { }

	[CompilerGenerated]
	public int get_LineLength() { }

	[CompilerGenerated]
	public int get_LinesCount() { }

	[CompilerGenerated]
	public ReadOnlyEnum<InventorySlotDescription> get_Slots() { }

	public ValueTuple<Int32, Int32> IndexToCoordinates(int index) { }

}

