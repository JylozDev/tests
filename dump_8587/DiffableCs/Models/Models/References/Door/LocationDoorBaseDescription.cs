namespace Models.References.Door;

public class LocationDoorBaseDescription : IEquatable<LocationDoorBaseDescription>
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DoorDescription <DoorDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <WorldPosition>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Quaternion <WorldOrientation>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly DoorOpenDirection <OpenDirection>k__BackingField; //Field offset: 0x48

	public DoorDescription DoorDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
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

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public DoorOpenDirection OpenDirection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Quaternion WorldOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 WorldPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public LocationDoorBaseDescription(int EntityId, DoorDescription DoorDescription, Vector3 InteractPoint, Vector3 WorldPosition, Quaternion WorldOrientation, DoorOpenDirection OpenDirection) { }

	[CompilerGenerated]
	protected LocationDoorBaseDescription(LocationDoorBaseDescription original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LocationDoorBaseDescription <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out DoorDescription DoorDescription, out Vector3 InteractPoint, out Vector3 WorldPosition, out Quaternion WorldOrientation, out DoorOpenDirection OpenDirection) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LocationDoorBaseDescription other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public DoorDescription get_DoorDescription() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public DoorOpenDirection get_OpenDirection() { }

	[CompilerGenerated]
	public Quaternion get_WorldOrientation() { }

	[CompilerGenerated]
	public Vector3 get_WorldPosition() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LocationDoorBaseDescription left, LocationDoorBaseDescription right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LocationDoorBaseDescription left, LocationDoorBaseDescription right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_DoorDescription(DoorDescription value) { }

	[CompilerGenerated]
	public void set_EntityId(int value) { }

	[CompilerGenerated]
	public void set_InteractPoint(Vector3 value) { }

	[CompilerGenerated]
	public void set_OpenDirection(DoorOpenDirection value) { }

	[CompilerGenerated]
	public void set_WorldOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_WorldPosition(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

