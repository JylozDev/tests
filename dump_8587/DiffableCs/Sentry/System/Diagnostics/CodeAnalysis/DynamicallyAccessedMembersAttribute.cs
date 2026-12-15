namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(28108, Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class DynamicallyAccessedMembersAttribute : Attribute
{
	[CompilerGenerated]
	private readonly DynamicallyAccessedMemberTypes <MemberTypes>k__BackingField; //Field offset: 0x10

	public DynamicallyAccessedMemberTypes MemberTypes
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes) { }

	[CompilerGenerated]
	public DynamicallyAccessedMemberTypes get_MemberTypes() { }

}

