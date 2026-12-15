namespace Framework.Http.Dto.Error;

[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Receipt), "receipt")]
[JsonDerivedType(typeof(GameServer), "game_server")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[Nullable(0)]
[NullableContext(1)]
public abstract class ReceiptError : IEquatable<ReceiptError>
{
	[Nullable(0)]
	internal sealed class Database : ReceiptError, IEquatable<Database>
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
		public virtual ReceiptError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ReceiptError other) { }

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

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.ReceiptError+DatabaseMessage>))]
	[NullableContext(0)]
	internal enum DatabaseMessage : int
	{
		Conflict = 0,
		UserNotFound = 1,
		Pool = 2,
		Other = 3,
	}

	[Nullable(0)]
	internal sealed class GameServer : ReceiptError, IEquatable<GameServer>
	{
		[CompilerGenerated]
		private readonly GameServerMessage <Message>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public GameServerMessage Message
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public GameServer(GameServerMessage Message) { }

		[CompilerGenerated]
		private GameServer(GameServer original) { }

		[CompilerGenerated]
		public virtual ReceiptError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out GameServerMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ReceiptError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(GameServer other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public GameServerMessage get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(GameServer left, GameServer right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(GameServer left, GameServer right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(GameServerMessage value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.ReceiptError+GameServerMessage>))]
	[NullableContext(0)]
	internal enum GameServerMessage : int
	{
		PaymentFailed = 0,
	}

	[Nullable(0)]
	internal sealed class Receipt : ReceiptError, IEquatable<Receipt>
	{
		[CompilerGenerated]
		private readonly ReceiptMessage <Message>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public ReceiptMessage Message
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Receipt(ReceiptMessage Message) { }

		[CompilerGenerated]
		private Receipt(Receipt original) { }

		[CompilerGenerated]
		public virtual ReceiptError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ReceiptMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ReceiptError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Receipt other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public ReceiptMessage get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Receipt left, Receipt right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Receipt left, Receipt right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(ReceiptMessage value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.ReceiptError+ReceiptMessage>))]
	[NullableContext(0)]
	internal enum ReceiptMessage : int
	{
		ProviderDisabled = 0,
		ValidationFailed = 1,
		RemoteRequestFailed = 2,
	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected ReceiptError(ReceiptError original) { }

	protected ReceiptError() { }

	[CompilerGenerated]
	public abstract ReceiptError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ReceiptError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ReceiptError left, ReceiptError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ReceiptError left, ReceiptError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

