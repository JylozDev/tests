namespace Framework.Network.Client.TransportPeer;

[Nullable(0)]
[NullableContext(1)]
public abstract class TransportPeerPacket : IEquatable<TransportPeerPacket>
{
	[Nullable(0)]
	internal class ConnectedTransportPeerPacket : TransportPeerPacket, IEquatable<ConnectedTransportPeerPacket>
	{
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public ConnectedTransportPeerPacket(long Ts) { }

		[CompilerGenerated]
		protected ConnectedTransportPeerPacket(ConnectedTransportPeerPacket original) { }

		[CompilerGenerated]
		public virtual TransportPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TransportPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ConnectedTransportPeerPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_Ts() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ConnectedTransportPeerPacket left, ConnectedTransportPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ConnectedTransportPeerPacket left, ConnectedTransportPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Ts(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class DisconnectedTransportPeerPacket : TransportPeerPacket, IEquatable<DisconnectedTransportPeerPacket>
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

		public DisconnectedTransportPeerPacket(long Ts, int Reason) { }

		[CompilerGenerated]
		protected DisconnectedTransportPeerPacket(DisconnectedTransportPeerPacket original) { }

		[CompilerGenerated]
		public virtual TransportPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out int Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TransportPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(DisconnectedTransportPeerPacket other) { }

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
		public static bool op_Equality(DisconnectedTransportPeerPacket left, DisconnectedTransportPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(DisconnectedTransportPeerPacket left, DisconnectedTransportPeerPacket right) { }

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
	internal class QualityUpdatedTransportPeerPacket : TransportPeerPacket, IEquatable<QualityUpdatedTransportPeerPacket>
	{
		[CompilerGenerated]
		private readonly int <RoundTripTime>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly float <PacketLoss>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly int <Mtu>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int Mtu
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public float PacketLoss
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public int RoundTripTime
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public QualityUpdatedTransportPeerPacket(int RoundTripTime, float PacketLoss, int Mtu) { }

		[CompilerGenerated]
		protected QualityUpdatedTransportPeerPacket(QualityUpdatedTransportPeerPacket original) { }

		[CompilerGenerated]
		public virtual TransportPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int RoundTripTime, out float PacketLoss, out int Mtu) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TransportPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(QualityUpdatedTransportPeerPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Mtu() { }

		[CompilerGenerated]
		public float get_PacketLoss() { }

		[CompilerGenerated]
		public int get_RoundTripTime() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(QualityUpdatedTransportPeerPacket left, QualityUpdatedTransportPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(QualityUpdatedTransportPeerPacket left, QualityUpdatedTransportPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Mtu(int value) { }

		[CompilerGenerated]
		public void set_PacketLoss(float value) { }

		[CompilerGenerated]
		public void set_RoundTripTime(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ReceivedTransportPeerPacket : TransportPeerPacket, IEquatable<ReceivedTransportPeerPacket>
	{
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly byte <Channel>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly IMemoryOwner<Byte> <Payload>k__BackingField; //Field offset: 0x20

		public byte Channel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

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

		public ReceivedTransportPeerPacket(long Ts, byte Channel, IMemoryOwner<Byte> Payload) { }

		[CompilerGenerated]
		protected ReceivedTransportPeerPacket(ReceivedTransportPeerPacket original) { }

		[CompilerGenerated]
		public virtual TransportPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out byte Channel, out IMemoryOwner<Byte>& Payload) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TransportPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ReceivedTransportPeerPacket other) { }

		[CompilerGenerated]
		public byte get_Channel() { }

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
		public static bool op_Equality(ReceivedTransportPeerPacket left, ReceivedTransportPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ReceivedTransportPeerPacket left, ReceivedTransportPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Channel(byte value) { }

		[CompilerGenerated]
		public void set_Payload(IMemoryOwner<Byte> value) { }

		[CompilerGenerated]
		public void set_Ts(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class StatisticUpdatedTransportPeerPacket : TransportPeerPacket, IEquatable<StatisticUpdatedTransportPeerPacket>
	{
		[CompilerGenerated]
		private readonly int <PacketsSent>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <PacketsLost>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly int <IncomingDataTotal>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly int <OutgoingDataTotal>k__BackingField; //Field offset: 0x1C

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int IncomingDataTotal
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int OutgoingDataTotal
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int PacketsLost
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int PacketsSent
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public StatisticUpdatedTransportPeerPacket(int PacketsSent, int PacketsLost, int IncomingDataTotal, int OutgoingDataTotal) { }

		[CompilerGenerated]
		protected StatisticUpdatedTransportPeerPacket(StatisticUpdatedTransportPeerPacket original) { }

		[CompilerGenerated]
		public virtual TransportPeerPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int PacketsSent, out int PacketsLost, out int IncomingDataTotal, out int OutgoingDataTotal) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StatisticUpdatedTransportPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TransportPeerPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_IncomingDataTotal() { }

		[CompilerGenerated]
		public int get_OutgoingDataTotal() { }

		[CompilerGenerated]
		public int get_PacketsLost() { }

		[CompilerGenerated]
		public int get_PacketsSent() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(StatisticUpdatedTransportPeerPacket left, StatisticUpdatedTransportPeerPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(StatisticUpdatedTransportPeerPacket left, StatisticUpdatedTransportPeerPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_IncomingDataTotal(int value) { }

		[CompilerGenerated]
		public void set_OutgoingDataTotal(int value) { }

		[CompilerGenerated]
		public void set_PacketsLost(int value) { }

		[CompilerGenerated]
		public void set_PacketsSent(int value) { }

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
	protected TransportPeerPacket(TransportPeerPacket original) { }

	protected TransportPeerPacket() { }

	[CompilerGenerated]
	public abstract TransportPeerPacket <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TransportPeerPacket other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TransportPeerPacket left, TransportPeerPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TransportPeerPacket left, TransportPeerPacket right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

