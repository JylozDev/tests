namespace Game.Battle.Map;

[Nullable(0)]
[NullableContext(1)]
public abstract class BuildingOwner : IEquatable<BuildingOwner>
{
	[Nullable(0)]
	internal class CantBeOwned : BuildingOwner, IEquatable<CantBeOwned>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected CantBeOwned(CantBeOwned original) { }

		public CantBeOwned() { }

		[CompilerGenerated]
		public virtual BuildingOwner <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(BuildingOwner other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CantBeOwned other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CantBeOwned left, CantBeOwned right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CantBeOwned left, CantBeOwned right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class NoOwner : BuildingOwner, IEquatable<NoOwner>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected NoOwner(NoOwner original) { }

		public NoOwner() { }

		[CompilerGenerated]
		public virtual BuildingOwner <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(BuildingOwner other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NoOwner other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NoOwner left, NoOwner right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NoOwner left, NoOwner right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class PlotOwner : BuildingOwner, IEquatable<PlotOwner>
	{
		[CompilerGenerated]
		private readonly PlotSlotDescription <PlotSlotDescription>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PlotSlotDescription PlotSlotDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PlotOwner(PlotSlotDescription PlotSlotDescription) { }

		[CompilerGenerated]
		protected PlotOwner(PlotOwner original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual BuildingOwner <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out PlotSlotDescription PlotSlotDescription) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(BuildingOwner other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PlotOwner other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public PlotSlotDescription get_PlotSlotDescription() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PlotOwner left, PlotOwner right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PlotOwner left, PlotOwner right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_PlotSlotDescription(PlotSlotDescription value) { }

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
	protected BuildingOwner(BuildingOwner original) { }

	protected BuildingOwner() { }

	[CompilerGenerated]
	public abstract BuildingOwner <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(BuildingOwner other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(BuildingOwner left, BuildingOwner right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(BuildingOwner left, BuildingOwner right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

