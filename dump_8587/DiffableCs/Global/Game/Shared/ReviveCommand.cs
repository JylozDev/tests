namespace Game.Shared;

[Nullable(0)]
[NullableContext(1)]
public abstract class ReviveCommand : INetworkCommand, IEquatable<ReviveCommand>
{

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected ReviveCommand(ReviveCommand original) { }

	protected ReviveCommand() { }

	[CompilerGenerated]
	public abstract ReviveCommand <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ReviveCommand other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ReviveCommand left, ReviveCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ReviveCommand left, ReviveCommand right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

