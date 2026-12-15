namespace Models.References.CargoExchangeWorkbench;

public class LocationCargoExchangeWorkbenchDescription : IEquatable<LocationCargoExchangeWorkbenchDescription>
{
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchEntityIds <EntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <LootSpawnPosition>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x68

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public CargoExchangeWorkbenchDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoExchangeWorkbenchEntityIds EntityIds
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

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3 InteractPoint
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

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationCargoExchangeWorkbenchDescription(CargoExchangeWorkbenchDescription Description, CargoExchangeWorkbenchEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb) { }

	[CompilerGenerated]
	protected LocationCargoExchangeWorkbenchDescription(LocationCargoExchangeWorkbenchDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationCargoExchangeWorkbenchDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out CargoExchangeWorkbenchDescription Description, out CargoExchangeWorkbenchEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB>& Obbs, out AABB Aabb) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationCargoExchangeWorkbenchDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchEntityIds get_EntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_LootSpawnPosition() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationCargoExchangeWorkbenchDescription left, LocationCargoExchangeWorkbenchDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationCargoExchangeWorkbenchDescription left, LocationCargoExchangeWorkbenchDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Aabb(AABB value) { }

	[CompilerGenerated]
	public void set_Description(CargoExchangeWorkbenchDescription value) { }

	[CompilerGenerated]
	public void set_EntityIds(CargoExchangeWorkbenchEntityIds value) { }

	[CompilerGenerated]
	public void set_InteractDescription(InteractDescription value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_LootSpawnPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_Obbs(IReadOnlyList<OBB> value) { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

