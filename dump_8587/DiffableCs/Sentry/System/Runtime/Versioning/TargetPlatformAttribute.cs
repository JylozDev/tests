namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets::Assembly (1))]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class TargetPlatformAttribute : OSPlatformAttribute
{

	public TargetPlatformAttribute(string platformName) { }

}

