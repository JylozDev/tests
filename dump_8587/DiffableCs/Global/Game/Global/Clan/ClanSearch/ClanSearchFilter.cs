namespace Game.Global.Clan.ClanSearch;

[Nullable(0)]
[NullableContext(1)]
public abstract class ClanSearchFilter : IEquatable<ClanSearchFilter>
{
	[Nullable(0)]
	internal class ByName : ClanSearchFilter, IEquatable<ByName>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected ByName(ByName original) { }

		public ByName() { }

		[CompilerGenerated]
		public virtual ClanSearchFilter <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanSearchFilter other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ByName other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ByName left, ByName right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ByName left, ByName right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class ByParameters : ClanSearchFilter, IEquatable<ByParameters>
	{
		[CompilerGenerated]
		private readonly bool <OpenedOnly>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly ClanLanguageDescription <Language>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public ClanLanguageDescription Language
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public bool OpenedOnly
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public ByParameters(bool OpenedOnly, ClanLanguageDescription Language) { }

		[CompilerGenerated]
		protected ByParameters(ByParameters original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanSearchFilter <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out bool OpenedOnly, out ClanLanguageDescription Language) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanSearchFilter other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ByParameters other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public ClanLanguageDescription get_Language() { }

		[CompilerGenerated]
		public bool get_OpenedOnly() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ByParameters left, ByParameters right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ByParameters left, ByParameters right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Language(ClanLanguageDescription value) { }

		[CompilerGenerated]
		public void set_OpenedOnly(bool value) { }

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
	protected ClanSearchFilter(ClanSearchFilter original) { }

	protected ClanSearchFilter() { }

	[CompilerGenerated]
	public abstract ClanSearchFilter <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ClanSearchFilter other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ClanSearchFilter left, ClanSearchFilter right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ClanSearchFilter left, ClanSearchFilter right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

