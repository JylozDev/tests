namespace ClientCore.BattleIncomingPackets;

public abstract class BattleDataPacket : IEquatable<BattleDataPacket>
{
	[CompilerGenerated]
	private readonly long <TickIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IBinaryReadStream <Stream>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IBinaryReadStream Stream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long TickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	protected BattleDataPacket(long TickIndex, IBinaryReadStream Stream) { }

	[CompilerGenerated]
	protected BattleDataPacket(BattleDataPacket original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract BattleDataPacket <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out long TickIndex, out IBinaryReadStream Stream) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(BattleDataPacket other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IBinaryReadStream get_Stream() { }

	[CompilerGenerated]
	public long get_TickIndex() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(BattleDataPacket left, BattleDataPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(BattleDataPacket left, BattleDataPacket right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Stream(IBinaryReadStream value) { }

	[CompilerGenerated]
	public void set_TickIndex(long value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

