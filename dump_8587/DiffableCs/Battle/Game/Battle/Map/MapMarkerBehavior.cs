namespace Game.Battle.Map;

[Nullable(0)]
[NullableContext(1)]
public abstract class MapMarkerBehavior : IEquatable<MapMarkerBehavior>
{
	[Nullable(0)]
	internal class Hide : MapMarkerBehavior, IEquatable<Hide>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected Hide(Hide original) { }

		public Hide() { }

		[CompilerGenerated]
		public virtual MapMarkerBehavior <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapMarkerBehavior other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Hide other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Hide left, Hide right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Hide left, Hide right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class None : MapMarkerBehavior, IEquatable<None>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected None(None original) { }

		public None() { }

		[CompilerGenerated]
		public virtual MapMarkerBehavior <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapMarkerBehavior other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(None other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(None left, None right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(None left, None right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Show : MapMarkerBehavior, IEquatable<Show>
	{
		[CompilerGenerated]
		private readonly MapPoint <MapPoint>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public MapPoint MapPoint
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Show(MapPoint MapPoint) { }

		[CompilerGenerated]
		protected Show(Show original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MapMarkerBehavior <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out MapPoint MapPoint) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapMarkerBehavior other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Show other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public MapPoint get_MapPoint() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Show left, Show right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Show left, Show right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_MapPoint(MapPoint value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected MapMarkerBehavior(MapMarkerBehavior original) { }

	protected MapMarkerBehavior() { }

	[CompilerGenerated]
	public abstract MapMarkerBehavior <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapMarkerBehavior other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapMarkerBehavior left, MapMarkerBehavior right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapMarkerBehavior left, MapMarkerBehavior right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

