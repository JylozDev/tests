namespace Framework.Network.Client.NetworkProtocol;

[Nullable(0)]
[NullableContext(1)]
public abstract class ProtocolPacket : IEquatable<ProtocolPacket>
{
	[Nullable(0)]
	internal class AckProtocolPacket : ProtocolPacket, IEquatable<AckProtocolPacket>
	{
		[CompilerGenerated]
		private readonly int <Id>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IMemoryOwner<Byte> <Payload>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int Id
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public IMemoryOwner<Byte> Payload
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public AckProtocolPacket(int Id, IMemoryOwner<Byte> Payload) { }

		[CompilerGenerated]
		protected AckProtocolPacket(AckProtocolPacket original) { }

		[CompilerGenerated]
		public virtual ProtocolPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int Id, out IMemoryOwner<Byte>& Payload) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ProtocolPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AckProtocolPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Id() { }

		[CompilerGenerated]
		public IMemoryOwner<Byte> get_Payload() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AckProtocolPacket left, AckProtocolPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AckProtocolPacket left, AckProtocolPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Id(int value) { }

		[CompilerGenerated]
		public void set_Payload(IMemoryOwner<Byte> value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class FailProtocolPacket : ProtocolPacket, IEquatable<FailProtocolPacket>
	{
		[CompilerGenerated]
		private readonly int <Id>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IMemoryOwner<Byte> <Payload>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int Id
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public IMemoryOwner<Byte> Payload
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public FailProtocolPacket(int Id, IMemoryOwner<Byte> Payload) { }

		[CompilerGenerated]
		protected FailProtocolPacket(FailProtocolPacket original) { }

		[CompilerGenerated]
		public virtual ProtocolPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int Id, out IMemoryOwner<Byte>& Payload) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ProtocolPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(FailProtocolPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Id() { }

		[CompilerGenerated]
		public IMemoryOwner<Byte> get_Payload() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(FailProtocolPacket left, FailProtocolPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(FailProtocolPacket left, FailProtocolPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Id(int value) { }

		[CompilerGenerated]
		public void set_Payload(IMemoryOwner<Byte> value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class RequestProtocolPacket : ProtocolPacket, IEquatable<RequestProtocolPacket>
	{
		[CompilerGenerated]
		private readonly IMemoryOwner<Byte> <Payload>k__BackingField; //Field offset: 0x10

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

		public RequestProtocolPacket(IMemoryOwner<Byte> Payload) { }

		[CompilerGenerated]
		protected RequestProtocolPacket(RequestProtocolPacket original) { }

		[CompilerGenerated]
		public virtual ProtocolPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IMemoryOwner<Byte>& Payload) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ProtocolPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RequestProtocolPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IMemoryOwner<Byte> get_Payload() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RequestProtocolPacket left, RequestProtocolPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RequestProtocolPacket left, RequestProtocolPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Payload(IMemoryOwner<Byte> value) { }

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
	protected ProtocolPacket(ProtocolPacket original) { }

	protected ProtocolPacket() { }

	[CompilerGenerated]
	public abstract ProtocolPacket <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ProtocolPacket other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ProtocolPacket left, ProtocolPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ProtocolPacket left, ProtocolPacket right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

