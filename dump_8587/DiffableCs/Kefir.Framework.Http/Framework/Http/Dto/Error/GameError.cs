namespace Framework.Http.Dto.Error;

[JsonDerivedType(typeof(GameServer), "game_server")]
[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Deactivated), "deactivated")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[Nullable(0)]
[NullableContext(1)]
public abstract class GameError : IEquatable<GameError>
{
	[Nullable(0)]
	internal sealed class Database : GameError, IEquatable<Database>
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
		public virtual GameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(GameError other) { }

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

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.GameError+DatabaseMessage>))]
	[NullableContext(0)]
	internal enum DatabaseMessage : int
	{
		UserNotFound = 0,
		Pool = 1,
		Other = 2,
	}

	[Nullable(0)]
	internal sealed class Deactivated : GameError, IEquatable<Deactivated>
	{
		[CompilerGenerated]
		private readonly int <Reason>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[JsonPropertyName("reason")]
		[JsonRequired]
		public int Reason
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Deactivated(int Reason) { }

		[CompilerGenerated]
		private Deactivated(Deactivated original) { }

		[CompilerGenerated]
		public virtual GameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(GameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Deactivated other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Reason() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Deactivated left, Deactivated right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Deactivated left, Deactivated right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Reason(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal sealed class GameServer : GameError, IEquatable<GameServer>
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
		public virtual GameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out GameServerMessage Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(GameError other) { }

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

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Framework.Http.Dto.Error.GameError+GameServerMessage>))]
	[NullableContext(0)]
	internal enum GameServerMessage : int
	{
		AuthorizationFailed = 0,
	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected GameError(GameError original) { }

	protected GameError() { }

	[CompilerGenerated]
	public abstract GameError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(GameError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(GameError left, GameError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(GameError left, GameError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

