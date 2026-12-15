namespace Game.Realm.Map.Selection;

public abstract class RealmSelection : IEquatable<RealmSelection>
{
	internal class Building : RealmSelection, IEquatable<Building>
	{
		[CompilerGenerated]
		private readonly SettlementBuildingDescription <Description>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly SectorDescription <SectorDescription>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly Vector2Int <Coords>k__BackingField; //Field offset: 0x20

		public Vector2Int Coords
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public SettlementBuildingDescription Description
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

		public SectorDescription SectorDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Building(SettlementBuildingDescription Description, SectorDescription SectorDescription, Vector2Int Coords) { }

		[CompilerGenerated]
		protected Building(Building original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmSelection <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out SettlementBuildingDescription Description, out SectorDescription SectorDescription, out Vector2Int Coords) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmSelection other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Building other) { }

		[CompilerGenerated]
		public Vector2Int get_Coords() { }

		[CompilerGenerated]
		public SettlementBuildingDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public SectorDescription get_SectorDescription() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Building left, Building right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Building left, Building right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Coords(Vector2Int value) { }

		[CompilerGenerated]
		public void set_Description(SettlementBuildingDescription value) { }

		[CompilerGenerated]
		public void set_SectorDescription(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Location : RealmSelection, IEquatable<Location>
	{
		[CompilerGenerated]
		private readonly LocationDescription <Description>k__BackingField; //Field offset: 0x10

		public LocationDescription Description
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

		public Location(LocationDescription Description) { }

		[CompilerGenerated]
		protected Location(Location original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmSelection <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocationDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmSelection other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Location other) { }

		[CompilerGenerated]
		public LocationDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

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
		public void set_Description(LocationDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Sector : RealmSelection, IEquatable<Sector>
	{
		[CompilerGenerated]
		private readonly SectorDescription <SectorDescription>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public SectorDescription SectorDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Sector(SectorDescription SectorDescription) { }

		[CompilerGenerated]
		protected Sector(Sector original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmSelection <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription SectorDescription) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmSelection other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Sector other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public SectorDescription get_SectorDescription() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Sector left, Sector right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Sector left, Sector right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_SectorDescription(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class SectorCenter : RealmSelection, IEquatable<SectorCenter>
	{
		[CompilerGenerated]
		private readonly SectorDescription <SectorDescription>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public SectorDescription SectorDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public SectorCenter(SectorDescription SectorDescription) { }

		[CompilerGenerated]
		protected SectorCenter(SectorCenter original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmSelection <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription SectorDescription) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmSelection other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SectorCenter other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public SectorDescription get_SectorDescription() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SectorCenter left, SectorCenter right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SectorCenter left, SectorCenter right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_SectorDescription(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Settlement : RealmSelection, IEquatable<Settlement>
	{
		[CompilerGenerated]
		private readonly SectorDescription <SectorDescription>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly SettlementDescription <Description>k__BackingField; //Field offset: 0x18

		public SettlementDescription Description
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

		public SectorDescription SectorDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Settlement(SectorDescription SectorDescription, SettlementDescription Description) { }

		[CompilerGenerated]
		protected Settlement(Settlement original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual RealmSelection <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription SectorDescription, out SettlementDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RealmSelection other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Settlement other) { }

		[CompilerGenerated]
		public SettlementDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public SectorDescription get_SectorDescription() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Settlement left, Settlement right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Settlement left, Settlement right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(SettlementDescription value) { }

		[CompilerGenerated]
		public void set_SectorDescription(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public bool IsRobberyLocation
	{
		 get { } //Length: 315
	}

	[CompilerGenerated]
	protected RealmSelection(RealmSelection original) { }

	protected RealmSelection() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract RealmSelection <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RealmSelection other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	public bool get_IsRobberyLocation() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RealmSelection left, RealmSelection right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RealmSelection left, RealmSelection right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

