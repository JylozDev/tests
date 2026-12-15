namespace Game.Battle.Map;

[Nullable(0)]
[NullableContext(1)]
public abstract class MapInfoPanelBehavior : IEquatable<MapInfoPanelBehavior>
{
	[Nullable(0)]
	internal class Hide : MapInfoPanelBehavior, IEquatable<Hide>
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
		public virtual MapInfoPanelBehavior <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapInfoPanelBehavior other) { }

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
	internal class None : MapInfoPanelBehavior, IEquatable<None>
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
		public virtual MapInfoPanelBehavior <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapInfoPanelBehavior other) { }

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
	internal class Show : MapInfoPanelBehavior, IEquatable<Show>
	{
		[CompilerGenerated]
		private readonly IMapMarkerModel <Building>k__BackingField; //Field offset: 0x10

		public IMapMarkerModel Building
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

		public Show(IMapMarkerModel Building) { }

		[CompilerGenerated]
		protected Show(Show original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MapInfoPanelBehavior <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IMapMarkerModel Building) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapInfoPanelBehavior other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Show other) { }

		[CompilerGenerated]
		public IMapMarkerModel get_Building() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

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
		public void set_Building(IMapMarkerModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class ShowInfo : MapInfoPanelBehavior, IEquatable<ShowInfo>
	{
		[CompilerGenerated]
		private readonly IMapMarkerModel <MapMarkerModel>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public IMapMarkerModel MapMarkerModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ShowInfo(IMapMarkerModel MapMarkerModel) { }

		[CompilerGenerated]
		protected ShowInfo(ShowInfo original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MapInfoPanelBehavior <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IMapMarkerModel MapMarkerModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MapInfoPanelBehavior other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ShowInfo other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IMapMarkerModel get_MapMarkerModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ShowInfo left, ShowInfo right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ShowInfo left, ShowInfo right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_MapMarkerModel(IMapMarkerModel value) { }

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
	protected MapInfoPanelBehavior(MapInfoPanelBehavior original) { }

	protected MapInfoPanelBehavior() { }

	[CompilerGenerated]
	public abstract MapInfoPanelBehavior <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MapInfoPanelBehavior other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MapInfoPanelBehavior left, MapInfoPanelBehavior right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MapInfoPanelBehavior left, MapInfoPanelBehavior right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

