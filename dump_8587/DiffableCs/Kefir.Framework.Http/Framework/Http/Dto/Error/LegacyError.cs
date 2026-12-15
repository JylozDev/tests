namespace Framework.Http.Dto.Error;

[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(LegacyAuth), "legacy_auth")]
[JsonDerivedType(typeof(RepeatedMigration), "repeated_migration")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[Nullable(0)]
[NullableContext(1)]
public abstract class LegacyError : IEquatable<LegacyError>
{
	[Nullable(0)]
	internal sealed class Database : LegacyError, IEquatable<Database>
	{
		[CompilerGenerated]
		private readonly DatabaseMessage <Message>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public DatabaseMessage Message
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Database(DatabaseMessage Message) { }

		[CompilerGenerated]
		private Database(Database original) { }

		[CompilerGenerated]
		public virtual LegacyError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(LegacyError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Database other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public DatabaseMessage get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Database left, Database right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Database left, Database right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(DatabaseMessage value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.LegacyError+DatabaseMessage>))]
	[NullableContext(0)]
	internal enum DatabaseMessage : int
	{
		Pool = 0,
		Other = 1,
	}

	[Nullable(0)]
	internal sealed class LegacyAuth : LegacyError, IEquatable<LegacyAuth>
	{
		[CompilerGenerated]
		private readonly LegacyAuthMessage <Message>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public LegacyAuthMessage Message
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public LegacyAuth(LegacyAuthMessage Message) { }

		[CompilerGenerated]
		private LegacyAuth(LegacyAuth original) { }

		[CompilerGenerated]
		public virtual LegacyError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LegacyAuthMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(LegacyError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LegacyAuth other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public LegacyAuthMessage get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LegacyAuth left, LegacyAuth right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LegacyAuth left, LegacyAuth right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(LegacyAuthMessage value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.LegacyError+LegacyAuthMessage>))]
	[NullableContext(0)]
	internal enum LegacyAuthMessage : int
	{
		InvalidToken = 0,
		Disabled = 1,
	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.LegacyError+MigratedAccount>))]
	[NullableContext(0)]
	internal enum MigratedAccount : int
	{
		Guest = 0,
		Linked = 1,
		Deactivated = 2,
	}

	[Nullable(0)]
	internal sealed class RepeatedMigration : LegacyError, IEquatable<RepeatedMigration>
	{
		[CompilerGenerated]
		private readonly MigratedAccount <Account>k__BackingField; //Field offset: 0x10

		[JsonPropertyName("account")]
		[JsonRequired]
		public MigratedAccount Account
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public RepeatedMigration(MigratedAccount Account) { }

		[CompilerGenerated]
		private RepeatedMigration(RepeatedMigration original) { }

		[CompilerGenerated]
		public virtual LegacyError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out MigratedAccount Account) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(LegacyError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RepeatedMigration other) { }

		[CompilerGenerated]
		public MigratedAccount get_Account() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RepeatedMigration left, RepeatedMigration right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RepeatedMigration left, RepeatedMigration right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Account(MigratedAccount value) { }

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
	protected LegacyError(LegacyError original) { }

	protected LegacyError() { }

	[CompilerGenerated]
	public abstract LegacyError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LegacyError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LegacyError left, LegacyError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LegacyError left, LegacyError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

