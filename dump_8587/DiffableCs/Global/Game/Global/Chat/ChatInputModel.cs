namespace Game.Global.Chat;

public abstract class ChatInputModel : IEquatable<ChatInputModel>
{
	internal class NoInput : ChatInputModel, IEquatable<NoInput>
	{
		internal enum NoInputReason : int
		{
			Unavailable = 0,
			Readonly = 1,
			Cooldown = 2,
			Restricted = 3,
		}

		[CompilerGenerated]
		private readonly NoInputReason <Reason>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IText <Warning>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly long <CooldownEndTs>k__BackingField; //Field offset: 0x20

		public long CooldownEndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public NoInputReason Reason
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public IText Warning
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public NoInput(NoInputReason Reason, IText Warning = null, long CooldownEndTs = 0) { }

		[CompilerGenerated]
		protected NoInput(NoInput original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ChatInputModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out NoInputReason Reason, out IText Warning, out long CooldownEndTs) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ChatInputModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NoInput other) { }

		[CompilerGenerated]
		public long get_CooldownEndTs() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public NoInputReason get_Reason() { }

		[CompilerGenerated]
		public IText get_Warning() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NoInput left, NoInput right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NoInput left, NoInput right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_CooldownEndTs(long value) { }

		[CompilerGenerated]
		public void set_Reason(NoInputReason value) { }

		[CompilerGenerated]
		public void set_Warning(IText value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class PrivateRoomInput : RoomInput, IEquatable<PrivateRoomInput>
	{

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public virtual IRoomConnection ReportRoom
		{
			 get { } //Length: 3
		}

		public PrivateRoomInput(IRoomConnection Room, ExpiringResourceModel Cooldown, INow Now, Func<String, IMessage> BuildMessage) { }

		[CompilerGenerated]
		protected PrivateRoomInput(PrivateRoomInput original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ChatInputModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IRoomConnection Room, out ExpiringResourceModel Cooldown, out INow Now, out Func<String, IMessage>& BuildMessage) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(RoomInput other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PrivateRoomInput other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public virtual IRoomConnection get_ReportRoom() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PrivateRoomInput left, PrivateRoomInput right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PrivateRoomInput left, PrivateRoomInput right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class RestrictedInput : NoInput, IEquatable<RestrictedInput>
	{
		[CompilerGenerated]
		private readonly RoomInput <Input>k__BackingField; //Field offset: 0x28

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public RoomInput Input
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public virtual IRoomConnection ReportRoom
		{
			 get { } //Length: 42
		}

		public RestrictedInput(RoomInput Input) { }

		[CompilerGenerated]
		protected RestrictedInput(RestrictedInput original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ChatInputModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out RoomInput Input) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(NoInput other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RestrictedInput other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public RoomInput get_Input() { }

		public virtual IRoomConnection get_ReportRoom() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RestrictedInput left, RestrictedInput right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RestrictedInput left, RestrictedInput right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Input(RoomInput value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class RoomInput : ChatInputModel, IEquatable<RoomInput>
	{
		[CompilerGenerated]
		private readonly IRoomConnection <Room>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly ExpiringResourceModel <Cooldown>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly INow <Now>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly Func<String, IMessage> <BuildMessage>k__BackingField; //Field offset: 0x28

		public Func<String, IMessage> BuildMessage
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ExpiringResourceModel Cooldown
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

		public virtual bool IsInteractable
		{
			 get { } //Length: 3
		}

		public INow Now
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public virtual IRoomConnection ReportRoom
		{
			 get { } //Length: 5
		}

		public IRoomConnection Room
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RoomInput(IRoomConnection Room, ExpiringResourceModel Cooldown, INow Now, Func<String, IMessage> BuildMessage) { }

		[CompilerGenerated]
		protected RoomInput(RoomInput original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ChatInputModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IRoomConnection Room, out ExpiringResourceModel Cooldown, out INow Now, out Func<String, IMessage>& BuildMessage) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RoomInput other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ChatInputModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public Func<String, IMessage> get_BuildMessage() { }

		[CompilerGenerated]
		public ExpiringResourceModel get_Cooldown() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public virtual bool get_IsInteractable() { }

		[CompilerGenerated]
		public INow get_Now() { }

		public virtual IRoomConnection get_ReportRoom() { }

		[CompilerGenerated]
		public IRoomConnection get_Room() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RoomInput left, RoomInput right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RoomInput left, RoomInput right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_BuildMessage(Func<String, IMessage> value) { }

		[CompilerGenerated]
		public void set_Cooldown(ExpiringResourceModel value) { }

		[CompilerGenerated]
		public void set_Now(INow value) { }

		[CompilerGenerated]
		public void set_Room(IRoomConnection value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	public static readonly NoInput InputUnavailable; //Field offset: 0x0

	public int CharactersLimit
	{
		 get { } //Length: 79
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public override bool IsInteractable
	{
		 get { } //Length: 3
	}

	public override IRoomConnection ReportRoom
	{
		 get { } //Length: 3
	}

	private static ChatInputModel() { }

	[CompilerGenerated]
	protected ChatInputModel(ChatInputModel original) { }

	protected ChatInputModel() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract ChatInputModel <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ChatInputModel other) { }

	public int get_CharactersLimit() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	public override bool get_IsInteractable() { }

	public override IRoomConnection get_ReportRoom() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ChatInputModel left, ChatInputModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ChatInputModel left, ChatInputModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

