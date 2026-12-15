namespace Models.References.Inventory;

[BinarySerializable]
[IsReadOnly]
public struct InventoryItemCellsSize : IEquatable<InventoryItemCellsSize>
{
	[CompilerGenerated]
	private readonly int <CountX>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <CountY>k__BackingField; //Field offset: 0x4

	public int CountX
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public int CountY
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryItemCellsSize(int countX, int countY) { }

	public bool Equals(int countX, int countY) { }

	public override bool Equals(InventoryItemCellsSize other) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_CountX() { }

	[CompilerGenerated]
	public int get_CountY() { }

	public virtual int GetHashCode() { }

}

