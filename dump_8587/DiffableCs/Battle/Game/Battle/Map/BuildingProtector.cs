namespace Game.Battle.Map;

[Nullable(0)]
[NullableContext(1)]
public abstract class BuildingProtector : IEquatable<BuildingProtector>
{
	[NullableContext(0)]
	internal class BusinessProtector : BuildingProtector, IEquatable<BusinessProtector>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObjectTypeDescription>k__BackingField; //Field offset: 0x10

		public ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription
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

		public BusinessProtector(ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription) { }

		[CompilerGenerated]
		protected BusinessProtector(BusinessProtector original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual BuildingProtector <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(BuildingProtector other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BusinessProtector other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObjectTypeDescription() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BusinessProtector left, BusinessProtector right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BusinessProtector left, BusinessProtector right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObjectTypeDescription(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class NoProtector : BuildingProtector, IEquatable<NoProtector>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected NoProtector(NoProtector original) { }

		public NoProtector() { }

		[CompilerGenerated]
		public virtual BuildingProtector <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(BuildingProtector other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NoProtector other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NoProtector left, NoProtector right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NoProtector left, NoProtector right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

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
	protected BuildingProtector(BuildingProtector original) { }

	protected BuildingProtector() { }

	[CompilerGenerated]
	public abstract BuildingProtector <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(BuildingProtector other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(BuildingProtector left, BuildingProtector right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(BuildingProtector left, BuildingProtector right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

