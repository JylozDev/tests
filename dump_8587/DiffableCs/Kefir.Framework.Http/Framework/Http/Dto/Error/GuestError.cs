namespace Framework.Http.Dto.Error;

[JsonDerivedType(typeof(Database), "database")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[Nullable(0)]
[NullableContext(1)]
public abstract class GuestError : IEquatable<GuestError>
{
	[Nullable(0)]
	internal sealed class Database : GuestError, IEquatable<Database>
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
		public virtual GuestError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(GuestError other) { }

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

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.GuestError+DatabaseMessage>))]
	[NullableContext(0)]
	internal enum DatabaseMessage : int
	{
		Pool = 0,
		Other = 1,
	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected GuestError(GuestError original) { }

	protected GuestError() { }

	[CompilerGenerated]
	public abstract GuestError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(GuestError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(GuestError left, GuestError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(GuestError left, GuestError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

