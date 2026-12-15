namespace System.Runtime.Versioning;

[AttributeUsage(448, AllowMultiple = True, Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class UnsupportedOSPlatformGuardAttribute : OSPlatformAttribute
{

	public UnsupportedOSPlatformGuardAttribute(string platformName) { }

}

