namespace Models.References.Builder;

public class CompoundWallEntityIds : IEquatable<CompoundWallEntityIds>
{
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CompoundWallDoorSlotDescription, Int32> <DoorIds>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DefenseBlockEntityIds <DefenseBlockEntityIds>k__BackingField; //Field offset: 0x18

	public DefenseBlockEntityIds DefenseBlockEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, Int32> DoorIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public CompoundWallEntityIds(IReadOnlyDictionary<CompoundWallDoorSlotDescription, Int32> DoorIds, DefenseBlockEntityIds DefenseBlockEntityIds) { }

	[CompilerGenerated]
	protected CompoundWallEntityIds(CompoundWallEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CompoundWallEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CompoundWallDoorSlotDescription, Int32>& DoorIds, out DefenseBlockEntityIds DefenseBlockEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CompoundWallEntityIds other) { }

	[CompilerGenerated]
	public DefenseBlockEntityIds get_DefenseBlockEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, Int32> get_DoorIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CompoundWallEntityIds left, CompoundWallEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CompoundWallEntityIds left, CompoundWallEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_DefenseBlockEntityIds(DefenseBlockEntityIds value) { }

	[CompilerGenerated]
	public void set_DoorIds(IReadOnlyDictionary<CompoundWallDoorSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

