namespace Game.Shared;

[Nullable(0)]
[NullableContext(1)]
public class FindHubCommand : INetworkCommand, IEquatable<FindHubCommand>
{

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected FindHubCommand(FindHubCommand original) { }

	public FindHubCommand() { }

	[CompilerGenerated]
	public override FindHubCommand <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(FindHubCommand other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(FindHubCommand left, FindHubCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(FindHubCommand left, FindHubCommand right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

