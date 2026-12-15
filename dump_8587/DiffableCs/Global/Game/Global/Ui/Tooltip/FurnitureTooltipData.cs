namespace Game.Global.UI.Tooltip;

[Nullable(0)]
[NullableContext(1)]
public class FurnitureTooltipData : IEquatable<FurnitureTooltipData>
{
	[CompilerGenerated]
	private readonly int <CargoCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <InventoryCellCount>k__BackingField; //Field offset: 0x14

	public int CargoCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int InventoryCellCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public FurnitureTooltipData(int CargoCount, int InventoryCellCount) { }

	[CompilerGenerated]
	protected FurnitureTooltipData(FurnitureTooltipData original) { }

	[CompilerGenerated]
	public override FurnitureTooltipData <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int CargoCount, out int InventoryCellCount) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(FurnitureTooltipData other) { }

	[CompilerGenerated]
	public int get_CargoCount() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_InventoryCellCount() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(FurnitureTooltipData left, FurnitureTooltipData right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(FurnitureTooltipData left, FurnitureTooltipData right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CargoCount(int value) { }

	[CompilerGenerated]
	public void set_InventoryCellCount(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

