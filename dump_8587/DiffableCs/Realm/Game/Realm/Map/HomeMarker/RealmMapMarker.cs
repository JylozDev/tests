namespace Game.Realm.Map.HomeMarker;

public abstract class RealmMapMarker : IEquatable<RealmMapMarker>
{
	internal class Home : RealmMapMarker, IEquatable<Home>
	{
		[CompilerGenerated]
		private readonly IDisposableContent<RealmHomeMarkerView> <HomeContent>k__BackingField; //Field offset: 0x28

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public IDisposableContent<RealmHomeMarkerView> HomeContent
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Home(IDisposableContent<RealmHomeMarkerView> HomeContent, Vector3 TargetWorldPosition) { }

		[CompilerGenerated]
		protected Home(Home original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmMapMarker <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IDisposableContent<RealmHomeMarkerView>& HomeContent, out Vector3 TargetWorldPosition) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmMapMarker other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Home other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IDisposableContent<RealmHomeMarkerView> get_HomeContent() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Home left, Home right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Home left, Home right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_HomeContent(IDisposableContent<RealmHomeMarkerView> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Location : RealmMapMarker, IEquatable<Location>
	{
		[CompilerGenerated]
		private readonly IDisposableContent<RealmLocationMarkerView> <LocationContent>k__BackingField; //Field offset: 0x28

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public IDisposableContent<RealmLocationMarkerView> LocationContent
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Location(IDisposableContent<RealmLocationMarkerView> LocationContent, Vector3 TargetWorldPosition) { }

		[CompilerGenerated]
		protected Location(Location original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmMapMarker <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IDisposableContent<RealmLocationMarkerView>& LocationContent, out Vector3 TargetWorldPosition) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmMapMarker other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Location other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IDisposableContent<RealmLocationMarkerView> get_LocationContent() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Location left, Location right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Location left, Location right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_LocationContent(IDisposableContent<RealmLocationMarkerView> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly IDisposableContent<RealmMarkerView> <Content>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsLocked>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Vector3 <TargetWorldPosition>k__BackingField; //Field offset: 0x1C

	public IDisposableContent<RealmMarkerView> Content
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

	public bool IsLocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Vector3 TargetWorldPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	protected RealmMapMarker(IDisposableContent<RealmMarkerView> Content, Vector3 TargetWorldPosition, bool IsLocked) { }

	[CompilerGenerated]
	protected RealmMapMarker(RealmMapMarker original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract RealmMapMarker <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IDisposableContent<RealmMarkerView>& Content, out Vector3 TargetWorldPosition, out bool IsLocked) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RealmMapMarker other) { }

	[CompilerGenerated]
	public IDisposableContent<RealmMarkerView> get_Content() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public bool get_IsLocked() { }

	[CompilerGenerated]
	public Vector3 get_TargetWorldPosition() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RealmMapMarker left, RealmMapMarker right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RealmMapMarker left, RealmMapMarker right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Content(IDisposableContent<RealmMarkerView> value) { }

	[CompilerGenerated]
	public void set_IsLocked(bool value) { }

	[CompilerGenerated]
	public void set_TargetWorldPosition(Vector3 value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

