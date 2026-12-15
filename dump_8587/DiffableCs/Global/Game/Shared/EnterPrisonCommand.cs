namespace Game.Shared;

[Nullable(0)]
[NullableContext(1)]
public class EnterPrisonCommand : INetworkCommand, IEquatable<EnterPrisonCommand>
{

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected EnterPrisonCommand(EnterPrisonCommand original) { }

	public EnterPrisonCommand() { }

	[CompilerGenerated]
	public override EnterPrisonCommand <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(EnterPrisonCommand other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(EnterPrisonCommand left, EnterPrisonCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(EnterPrisonCommand left, EnterPrisonCommand right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

