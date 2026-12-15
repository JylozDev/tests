namespace Models.References.Inventory;

public class InventoryItem : IEquatable<InventoryItem>
{
	[CompilerGenerated]
	private readonly InventoryItemDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Ammo>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <Durability>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CumulativePoints>k__BackingField; //Field offset: 0x24

	public int Ammo
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InventoryItemDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Durability
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public InventoryItem(InventoryItemDescription Description, int Count, int Ammo, int Durability, int CumulativePoints) { }

	[CompilerGenerated]
	protected InventoryItem(InventoryItem original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override InventoryItem <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out InventoryItemDescription Description, out int Count, out int Ammo, out int Durability, out int CumulativePoints) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(InventoryItem other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_Ammo() { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public int get_CumulativePoints() { }

	[CompilerGenerated]
	public InventoryItemDescription get_Description() { }

	[CompilerGenerated]
	public int get_Durability() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(InventoryItem left, InventoryItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(InventoryItem left, InventoryItem right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Ammo(int value) { }

	[CompilerGenerated]
	public void set_Count(int value) { }

	[CompilerGenerated]
	public void set_CumulativePoints(int value) { }

	[CompilerGenerated]
	public void set_Description(InventoryItemDescription value) { }

	[CompilerGenerated]
	public void set_Durability(int value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

