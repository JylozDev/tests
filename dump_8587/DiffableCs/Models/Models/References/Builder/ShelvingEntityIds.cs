namespace Models.References.Builder;

public class ShelvingEntityIds : IEquatable<ShelvingEntityIds>
{
	[CompilerGenerated]
	private readonly int <ModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CargoInventorySlotDescription, Int32> <SlotEntityIds>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public int ModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IReadOnlyDictionary<CargoInventorySlotDescription, Int32> SlotEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ShelvingEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoInventorySlotDescription, Int32> SlotEntityIds) { }

	[CompilerGenerated]
	protected ShelvingEntityIds(ShelvingEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ShelvingEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoInventorySlotDescription, Int32>& SlotEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ShelvingEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_ModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CargoInventorySlotDescription, Int32> get_SlotEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ShelvingEntityIds left, ShelvingEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ShelvingEntityIds left, ShelvingEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_SlotEntityIds(IReadOnlyDictionary<CargoInventorySlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

