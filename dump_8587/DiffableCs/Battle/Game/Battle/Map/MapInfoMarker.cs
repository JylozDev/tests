namespace Game.Battle.Map;

public class MapInfoMarker : MapPoint, IEquatable<MapInfoMarker>
{
	[CompilerGenerated]
	private readonly IMapMarkerModel <MarkerModel>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IMapMarkerModel MarkerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MapInfoMarker(IMapMarkerModel MarkerModel) { }

	[CompilerGenerated]
	protected MapInfoMarker(MapInfoMarker original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual MapPoint <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IMapMarkerModel MarkerModel) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(MapPoint other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapInfoMarker other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IMapMarkerModel get_MarkerModel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapInfoMarker left, MapInfoMarker right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapInfoMarker left, MapInfoMarker right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_MarkerModel(IMapMarkerModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

