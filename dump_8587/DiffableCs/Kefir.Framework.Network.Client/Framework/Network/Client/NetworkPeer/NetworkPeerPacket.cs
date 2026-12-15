namespace Framework.Network.Client.NetworkPeer;

[Nullable(0)]
[NullableContext(1)]
public abstract class NetworkPeerPacket : IEquatable<NetworkPeerPacket>
{
	[Nullable(0)]
	internal class DisconnectedNetworkPeerPacket : NetworkPeerPacket, IEquatable<DisconnectedNetworkPeerPacket>
	{
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <Reason>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int Reason
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public DisconnectedNetworkPeerPacket(long Ts, int Reason) { }

		[CompilerGenerated]
		protected DisconnectedNetworkPeerPacket(DisconnectedNetworkPeerPacket original) { }

		[CompilerGenerated]
		public virtual NetworkPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out int Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(NetworkPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(DisconnectedNetworkPeerPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Reason() { }

		[CompilerGenerated]
		public long get_Ts() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(DisconnectedNetworkPeerPacket left, DisconnectedNetworkPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(DisconnectedNetworkPeerPacket left, DisconnectedNetworkPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Reason(int value) { }

		[CompilerGenerated]
		public void set_Ts(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ReceivedNetworkPeerPacket : NetworkPeerPacket, IEquatable<ReceivedNetworkPeerPacket>
	{
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IMemoryOwner<Byte> <Payload>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public IMemoryOwner<Byte> Payload
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public ReceivedNetworkPeerPacket(long Ts, IMemoryOwner<Byte> Payload) { }

		[CompilerGenerated]
		protected ReceivedNetworkPeerPacket(ReceivedNetworkPeerPacket original) { }

		[CompilerGenerated]
		public virtual NetworkPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out IMemoryOwner<Byte>& Payload) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(NetworkPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ReceivedNetworkPeerPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IMemoryOwner<Byte> get_Payload() { }

		[CompilerGenerated]
		public long get_Ts() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ReceivedNetworkPeerPacket left, ReceivedNetworkPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ReceivedNetworkPeerPacket left, ReceivedNetworkPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Payload(IMemoryOwner<Byte> value) { }

		[CompilerGenerated]
		public void set_Ts(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class UnreliableReceivedNetworkPeerPacket : NetworkPeerPacket, IEquatable<UnreliableReceivedNetworkPeerPacket>
	{
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IMemoryOwner<Byte> <Payload>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public IMemoryOwner<Byte> Payload
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public UnreliableReceivedNetworkPeerPacket(long Ts, IMemoryOwner<Byte> Payload) { }

		[CompilerGenerated]
		protected UnreliableReceivedNetworkPeerPacket(UnreliableReceivedNetworkPeerPacket original) { }

		[CompilerGenerated]
		public virtual NetworkPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out IMemoryOwner<Byte>& Payload) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(NetworkPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(UnreliableReceivedNetworkPeerPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IMemoryOwner<Byte> get_Payload() { }

		[CompilerGenerated]
		public long get_Ts() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(UnreliableReceivedNetworkPeerPacket left, UnreliableReceivedNetworkPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(UnreliableReceivedNetworkPeerPacket left, UnreliableReceivedNetworkPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Payload(IMemoryOwner<Byte> value) { }

		[CompilerGenerated]
		public void set_Ts(long value) { }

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
	protected NetworkPeerPacket(NetworkPeerPacket original) { }

	protected NetworkPeerPacket() { }

	[CompilerGenerated]
	public abstract NetworkPeerPacket <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(NetworkPeerPacket other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(NetworkPeerPacket left, NetworkPeerPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(NetworkPeerPacket left, NetworkPeerPacket right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

