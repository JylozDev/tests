namespace Models.References.CargoProductionWorkbench;

public class LocationCargoProductionWorkbenchDescription : IEquatable<LocationCargoProductionWorkbenchDescription>
{
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchEntityIds <EntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Vector3 <InputInteractPoint>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly InteractDescription <InputInteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3[] <OutputInteractPointSlots>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Vector3 <LootSpawnPosition>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x70

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		 set { } //Length: 21
	}

	public CargoProductionWorkbenchDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoProductionWorkbenchEntityIds EntityIds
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

	public InteractDescription InputInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 InputInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3 LootSpawnPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3[] OutputInteractPointSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationCargoProductionWorkbenchDescription(CargoProductionWorkbenchDescription Description, CargoProductionWorkbenchEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InputInteractPoint, InteractDescription InputInteractDescription, Vector3[] OutputInteractPointSlots, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb) { }

	[CompilerGenerated]
	protected LocationCargoProductionWorkbenchDescription(LocationCargoProductionWorkbenchDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationCargoProductionWorkbenchDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out CargoProductionWorkbenchDescription Description, out CargoProductionWorkbenchEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InputInteractPoint, out InteractDescription InputInteractDescription, out Vector3[] OutputInteractPointSlots, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB>& Obbs, out AABB Aabb) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationCargoProductionWorkbenchDescription other) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchEntityIds get_EntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public InteractDescription get_InputInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InputInteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_LootSpawnPosition() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3[] get_OutputInteractPointSlots() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationCargoProductionWorkbenchDescription left, LocationCargoProductionWorkbenchDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationCargoProductionWorkbenchDescription left, LocationCargoProductionWorkbenchDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_Description(CargoProductionWorkbenchDescription value) { }

	[CompilerGenerated]
	public void set_EntityIds(CargoProductionWorkbenchEntityIds value) { }

	[CompilerGenerated]
	public void set_InputInteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InputInteractPoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_LootSpawnPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_Obbs(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_OutputInteractPointSlots(Vector3[] value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

