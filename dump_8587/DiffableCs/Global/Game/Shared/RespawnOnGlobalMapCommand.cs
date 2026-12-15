namespace Game.Shared;

[Nullable(0)]
[NullableContext(1)]
public class RespawnOnGlobalMapCommand : ReviveCommand, IEquatable<RespawnOnGlobalMapCommand>
{

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected RespawnOnGlobalMapCommand(RespawnOnGlobalMapCommand original) { }

	public RespawnOnGlobalMapCommand() { }

	[CompilerGenerated]
	public virtual ReviveCommand <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveCommand other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RespawnOnGlobalMapCommand other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RespawnOnGlobalMapCommand left, RespawnOnGlobalMapCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RespawnOnGlobalMapCommand left, RespawnOnGlobalMapCommand right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

