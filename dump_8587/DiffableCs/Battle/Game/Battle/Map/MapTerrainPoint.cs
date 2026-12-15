namespace Game.Battle.Map;

[Nullable(0)]
[NullableContext(1)]
public class MapTerrainPoint : MapPoint, IEquatable<MapTerrainPoint>
{
	[CompilerGenerated]
	private readonly Vector2 <Pos>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public Vector2 Pos
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public MapTerrainPoint(Vector2 Pos) { }

	[CompilerGenerated]
	protected MapTerrainPoint(MapTerrainPoint original) { }

	[CompilerGenerated]
	public virtual MapPoint <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Vector2 Pos) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(MapPoint other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapTerrainPoint other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public Vector2 get_Pos() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapTerrainPoint left, MapTerrainPoint right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapTerrainPoint left, MapTerrainPoint right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Pos(Vector2 value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

