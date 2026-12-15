namespace Game.Battle.Map;

public class MapBuildingPoint : MapPoint, IEquatable<MapBuildingPoint>
{
	[CompilerGenerated]
	private readonly IBuildingMapMarkerModel <Building>k__BackingField; //Field offset: 0x20

	public IBuildingMapMarkerModel Building
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public MapBuildingPoint(IBuildingMapMarkerModel Building) { }

	[CompilerGenerated]
	protected MapBuildingPoint(MapBuildingPoint original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual MapPoint <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IBuildingMapMarkerModel Building) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(MapPoint other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapBuildingPoint other) { }

	[CompilerGenerated]
	public IBuildingMapMarkerModel get_Building() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapBuildingPoint left, MapBuildingPoint right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapBuildingPoint left, MapBuildingPoint right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Building(IBuildingMapMarkerModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

