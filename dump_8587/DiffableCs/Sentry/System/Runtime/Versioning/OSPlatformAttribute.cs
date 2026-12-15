namespace System.Runtime.Versioning;

[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal abstract class OSPlatformAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <PlatformName>k__BackingField; //Field offset: 0x10

	public string PlatformName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected OSPlatformAttribute(string platformName) { }

	[CompilerGenerated]
	public string get_PlatformName() { }

}

