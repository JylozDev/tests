namespace Game.Global.UI.Map;

[Nullable(0)]
[NullableContext(1)]
public abstract class MapPosition : IEquatable<MapPosition>
{
	[Nullable(0)]
	internal class MapContentPosition : MapPosition, IEquatable<MapContentPosition>
	{
		[CompilerGenerated]
		private readonly Vector2 <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Vector2 Value
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public MapContentPosition(Vector2 Value) { }

		[CompilerGenerated]
		protected MapContentPosition(MapContentPosition original) { }

		[CompilerGenerated]
		public virtual MapPosition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapPosition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(MapContentPosition other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Vector2 get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(MapContentPosition left, MapContentPosition right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(MapContentPosition left, MapContentPosition right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(Vector2 value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class MapNormalizedPosition : MapPosition, IEquatable<MapNormalizedPosition>
	{
		[CompilerGenerated]
		private readonly Vector2 <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Vector2 Value
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public MapNormalizedPosition(Vector2 Value) { }

		[CompilerGenerated]
		protected MapNormalizedPosition(MapNormalizedPosition original) { }

		[CompilerGenerated]
		public virtual MapPosition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapPosition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(MapNormalizedPosition other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Vector2 get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(MapNormalizedPosition left, MapNormalizedPosition right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(MapNormalizedPosition left, MapNormalizedPosition right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(Vector2 value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ScreenPosition : MapPosition, IEquatable<ScreenPosition>
	{
		[CompilerGenerated]
		private readonly Vector2 <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Vector2 Value
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public ScreenPosition(Vector2 Value) { }

		[CompilerGenerated]
		protected ScreenPosition(ScreenPosition original) { }

		[CompilerGenerated]
		public virtual MapPosition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapPosition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ScreenPosition other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Vector2 get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ScreenPosition left, ScreenPosition right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ScreenPosition left, ScreenPosition right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(Vector2 value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ViewPortNormalizedPosition : MapPosition, IEquatable<ViewPortNormalizedPosition>
	{
		[CompilerGenerated]
		private readonly Vector2 <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Vector2 Value
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public ViewPortNormalizedPosition(Vector2 Value) { }

		[CompilerGenerated]
		protected ViewPortNormalizedPosition(ViewPortNormalizedPosition original) { }

		[CompilerGenerated]
		public virtual MapPosition <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapPosition other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ViewPortNormalizedPosition other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Vector2 get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ViewPortNormalizedPosition left, ViewPortNormalizedPosition right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ViewPortNormalizedPosition left, ViewPortNormalizedPosition right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(Vector2 value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected MapPosition(MapPosition original) { }

	protected MapPosition() { }

	[CompilerGenerated]
	public abstract MapPosition <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapPosition other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapPosition left, MapPosition right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapPosition left, MapPosition right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

