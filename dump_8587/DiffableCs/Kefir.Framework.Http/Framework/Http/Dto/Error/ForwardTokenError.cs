namespace Framework.Http.Dto.Error;

[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Token), "token")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[Nullable(0)]
[NullableContext(1)]
public abstract class ForwardTokenError : IEquatable<ForwardTokenError>
{
	[Nullable(0)]
	internal sealed class Database : ForwardTokenError, IEquatable<Database>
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
		public virtual ForwardTokenError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ForwardTokenError other) { }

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

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.ForwardTokenError+DatabaseMessage>))]
	[NullableContext(0)]
	internal enum DatabaseMessage : int
	{
		UserNotFound = 0,
		Pool = 1,
		Other = 2,
	}

	[Nullable(0)]
	internal sealed class Token : ForwardTokenError, IEquatable<Token>
	{
		[CompilerGenerated]
		private readonly TokenMessage <Message>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public TokenMessage Message
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Token(TokenMessage Message) { }

		[CompilerGenerated]
		private Token(Token original) { }

		[CompilerGenerated]
		public virtual ForwardTokenError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out TokenMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ForwardTokenError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Token other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public TokenMessage get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Token left, Token right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Token left, Token right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(TokenMessage value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.ForwardTokenError+TokenMessage>))]
	[NullableContext(0)]
	internal enum TokenMessage : int
	{
		GenerationDisabled = 0,
		GenerationFailed = 1,
	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected ForwardTokenError(ForwardTokenError original) { }

	protected ForwardTokenError() { }

	[CompilerGenerated]
	public abstract ForwardTokenError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ForwardTokenError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ForwardTokenError left, ForwardTokenError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ForwardTokenError left, ForwardTokenError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

