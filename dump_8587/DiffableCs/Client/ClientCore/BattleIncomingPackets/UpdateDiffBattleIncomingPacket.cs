namespace ClientCore.BattleIncomingPackets;

[Nullable(0)]
[NullableContext(1)]
public class UpdateDiffBattleIncomingPacket : BattleDataPacket, IEquatable<UpdateDiffBattleIncomingPacket>
{
	[CompilerGenerated]
	private readonly long <FromTickIndex>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public long FromTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[NullableContext(0)]
	public UpdateDiffBattleIncomingPacket(long FromTickIndex, long TickIndex, IBinaryReadStream Stream) { }

	[CompilerGenerated]
	protected UpdateDiffBattleIncomingPacket(UpdateDiffBattleIncomingPacket original) { }

	[CompilerGenerated]
	public virtual BattleDataPacket <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(0)]
	public void Deconstruct(out long FromTickIndex, out long TickIndex, out IBinaryReadStream Stream) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(BattleDataPacket other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(UpdateDiffBattleIncomingPacket other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public long get_FromTickIndex() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(UpdateDiffBattleIncomingPacket left, UpdateDiffBattleIncomingPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(UpdateDiffBattleIncomingPacket left, UpdateDiffBattleIncomingPacket right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_FromTickIndex(long value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

