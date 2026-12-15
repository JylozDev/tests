namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Method (64), Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class SuppressGCTransitionAttribute : Attribute
{

	public SuppressGCTransitionAttribute() { }

}

