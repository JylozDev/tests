namespace Game.Targets;

[Nullable(0)]
[NullableContext(1)]
public abstract class TargetName : IEquatable<TargetName>
{

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected TargetName(TargetName original) { }

	protected TargetName() { }

	[CompilerGenerated]
	public abstract TargetName <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TargetName other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TargetName left, TargetName right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TargetName left, TargetName right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

