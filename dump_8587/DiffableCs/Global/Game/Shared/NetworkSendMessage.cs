namespace Game.Shared;

public class NetworkSendMessage : IEquatable<NetworkSendMessage>
{
	[CompilerGenerated]
	private readonly IRoomConnection <RoomConnection>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IMessage <Message>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <ClearCommandAfterSending>k__BackingField; //Field offset: 0x20

	public bool ClearCommandAfterSending
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IMessage Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IRoomConnection RoomConnection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public NetworkSendMessage(IRoomConnection RoomConnection, IMessage Message, bool ClearCommandAfterSending = false) { }

	[CompilerGenerated]
	protected NetworkSendMessage(NetworkSendMessage original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override NetworkSendMessage <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IRoomConnection RoomConnection, out IMessage Message, out bool ClearCommandAfterSending) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(NetworkSendMessage other) { }

	[CompilerGenerated]
	public bool get_ClearCommandAfterSending() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IMessage get_Message() { }

	[CompilerGenerated]
	public IRoomConnection get_RoomConnection() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(NetworkSendMessage left, NetworkSendMessage right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(NetworkSendMessage left, NetworkSendMessage right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ClearCommandAfterSending(bool value) { }

	[CompilerGenerated]
	public void set_Message(IMessage value) { }

	[CompilerGenerated]
	public void set_RoomConnection(IRoomConnection value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

