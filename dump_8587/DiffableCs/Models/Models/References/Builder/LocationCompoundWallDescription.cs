namespace Models.References.Builder;

public class LocationCompoundWallDescription : IEquatable<LocationCompoundWallDescription>
{
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> <Doors>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocationDefenseBlockDescription <DefenseBlockDescription>k__BackingField; //Field offset: 0x38

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public LocationDefenseBlockDescription DefenseBlockDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors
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

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationCompoundWallDescription(IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription) { }

	[CompilerGenerated]
	protected LocationCompoundWallDescription(LocationCompoundWallDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationCompoundWallDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription>& Doors, out IReadOnlyList<OBB>& Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationCompoundWallDescription other) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public LocationDefenseBlockDescription get_DefenseBlockDescription() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> get_Doors() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationCompoundWallDescription left, LocationCompoundWallDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationCompoundWallDescription left, LocationCompoundWallDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_DefenseBlockDescription(LocationDefenseBlockDescription value) { }

	[CompilerGenerated]
	public void set_Doors(IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> value) { }

	[CompilerGenerated]
	public void set_Obbs(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

