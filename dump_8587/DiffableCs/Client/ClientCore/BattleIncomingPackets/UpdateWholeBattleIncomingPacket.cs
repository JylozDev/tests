namespace ClientCore.BattleIncomingPackets;

[Nullable(0)]
[NullableContext(1)]
public class UpdateWholeBattleIncomingPacket : BattleDataPacket, IEquatable<UpdateWholeBattleIncomingPacket>
{

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[NullableContext(0)]
	public UpdateWholeBattleIncomingPacket(long TickIndex, IBinaryReadStream Stream) { }

	[CompilerGenerated]
	protected UpdateWholeBattleIncomingPacket(UpdateWholeBattleIncomingPacket original) { }

	[CompilerGenerated]
	public virtual BattleDataPacket <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(0)]
	public void Deconstruct(out long TickIndex, out IBinaryReadStream Stream) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(BattleDataPacket other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(UpdateWholeBattleIncomingPacket other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(UpdateWholeBattleIncomingPacket left, UpdateWholeBattleIncomingPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(UpdateWholeBattleIncomingPacket left, UpdateWholeBattleIncomingPacket right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

