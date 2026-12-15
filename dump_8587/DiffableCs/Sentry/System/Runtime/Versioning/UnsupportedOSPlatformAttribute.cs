namespace System.Runtime.Versioning;

[AttributeUsage(2047, AllowMultiple = True, Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[Nullable(0)]
[NullableContext(2)]
internal sealed class UnsupportedOSPlatformAttribute : OSPlatformAttribute
{
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x18

	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[NullableContext(1)]
	public UnsupportedOSPlatformAttribute(string platformName) { }

	[NullableContext(1)]
	public UnsupportedOSPlatformAttribute(string platformName, string message) { }

	[CompilerGenerated]
	public string get_Message() { }

}

