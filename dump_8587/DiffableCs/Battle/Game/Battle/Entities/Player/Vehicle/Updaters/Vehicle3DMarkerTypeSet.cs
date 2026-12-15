namespace Game.Battle.Entities.Player.Vehicle.Updaters;

[Nullable(0)]
[NullableContext(1)]
public class Vehicle3DMarkerTypeSet : IEquatable<Vehicle3DMarkerTypeSet>
{
	[CompilerGenerated]
	private readonly MapMarkerType <Own>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MapMarkerType <Party>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly MapMarkerType <Clan>k__BackingField; //Field offset: 0x18

	public MapMarkerType Clan
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public MapMarkerType Own
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MapMarkerType Party
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Vehicle3DMarkerTypeSet(MapMarkerType Own, MapMarkerType Party, MapMarkerType Clan) { }

	[CompilerGenerated]
	protected Vehicle3DMarkerTypeSet(Vehicle3DMarkerTypeSet original) { }

	[CompilerGenerated]
	public override Vehicle3DMarkerTypeSet <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out MapMarkerType Own, out MapMarkerType Party, out MapMarkerType Clan) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(Vehicle3DMarkerTypeSet other) { }

	[CompilerGenerated]
	public MapMarkerType get_Clan() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public MapMarkerType get_Own() { }

	[CompilerGenerated]
	public MapMarkerType get_Party() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(Vehicle3DMarkerTypeSet left, Vehicle3DMarkerTypeSet right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(Vehicle3DMarkerTypeSet left, Vehicle3DMarkerTypeSet right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Clan(MapMarkerType value) { }

	[CompilerGenerated]
	public void set_Own(MapMarkerType value) { }

	[CompilerGenerated]
	public void set_Party(MapMarkerType value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

