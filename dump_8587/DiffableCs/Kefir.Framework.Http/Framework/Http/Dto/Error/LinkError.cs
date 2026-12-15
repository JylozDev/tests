namespace Framework.Http.Dto.Error;

[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Authorization), "authorization")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[Nullable(0)]
[NullableContext(1)]
public abstract class LinkError : IEquatable<LinkError>
{
	[Nullable(0)]
	internal sealed class Authorization : LinkError, IEquatable<Authorization>
	{
		[CompilerGenerated]
		private readonly AuthorizationMessage <Message>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public AuthorizationMessage Message
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Authorization(AuthorizationMessage Message) { }

		[CompilerGenerated]
		private Authorization(Authorization original) { }

		[CompilerGenerated]
		public virtual LinkError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out AuthorizationMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(LinkError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Authorization other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public AuthorizationMessage get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Authorization left, Authorization right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Authorization left, Authorization right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(AuthorizationMessage value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.LinkError+AuthorizationMessage>))]
	[NullableContext(0)]
	internal enum AuthorizationMessage : int
	{
		ValidationFailed = 0,
		RemoteRequestFailed = 1,
	}

	[Nullable(0)]
	internal sealed class Database : LinkError, IEquatable<Database>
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
		public virtual LinkError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(LinkError other) { }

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

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.LinkError+DatabaseMessage>))]
	[NullableContext(0)]
	internal enum DatabaseMessage : int
	{
		UserNotFound = 0,
		Conflict = 1,
		Pool = 2,
		Other = 3,
	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected LinkError(LinkError original) { }

	protected LinkError() { }

	[CompilerGenerated]
	public abstract LinkError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LinkError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LinkError left, LinkError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LinkError left, LinkError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

