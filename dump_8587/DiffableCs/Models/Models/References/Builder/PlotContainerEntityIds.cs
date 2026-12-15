namespace Models.References.Builder;

[Nullable(0)]
[NullableContext(1)]
public class PlotContainerEntityIds : IEquatable<PlotContainerEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <InventoryEntityId>k__BackingField; //Field offset: 0x14

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int InventoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PlotContainerEntityIds(int ModelEntityId, int InventoryEntityId) { }

	[CompilerGenerated]
	protected PlotContainerEntityIds(PlotContainerEntityIds original) { }

	[CompilerGenerated]
	public override PlotContainerEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out int InventoryEntityId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PlotContainerEntityIds other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_InventoryEntityId() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PlotContainerEntityIds left, PlotContainerEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PlotContainerEntityIds left, PlotContainerEntityIds right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_InventoryEntityId(int value) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

