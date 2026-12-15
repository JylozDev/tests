namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::Constructor (32))]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class SetsRequiredMembersAttribute : Attribute
{

	public SetsRequiredMembersAttribute() { }

}

