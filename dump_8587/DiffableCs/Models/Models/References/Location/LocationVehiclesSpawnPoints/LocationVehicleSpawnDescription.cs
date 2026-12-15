namespace Models.References.Location.LocationVehiclesSpawnPoints;

[BinarySerializable]
public class LocationVehicleSpawnDescription : IEquatable<LocationVehicleSpawnDescription>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationVehicleSpawnPointDescription> <Points>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IReadOnlyList<LocationVehicleSpawnPointDescription> Points
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationVehicleSpawnDescription(IReadOnlyList<LocationVehicleSpawnPointDescription> Points) { }

	[CompilerGenerated]
	protected LocationVehicleSpawnDescription(LocationVehicleSpawnDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationVehicleSpawnDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<LocationVehicleSpawnPointDescription>& Points) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationVehicleSpawnDescription other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationVehicleSpawnPointDescription> get_Points() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationVehicleSpawnDescription left, LocationVehicleSpawnDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationVehicleSpawnDescription left, LocationVehicleSpawnDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Points(IReadOnlyList<LocationVehicleSpawnPointDescription> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

