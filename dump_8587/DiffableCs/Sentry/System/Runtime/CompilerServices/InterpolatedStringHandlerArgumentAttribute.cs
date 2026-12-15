namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Parameter (2048))]
[DebuggerNonUserCode]
[Description("https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.interpolatedstringhandlerargumentattribute")]
[ExcludeFromCodeCoverage]
internal sealed class InterpolatedStringHandlerArgumentAttribute : Attribute
{
	[CompilerGenerated]
	private readonly String[] <Arguments>k__BackingField; //Field offset: 0x10

	public String[] Arguments
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InterpolatedStringHandlerArgumentAttribute(string argument) { }

	public InterpolatedStringHandlerArgumentAttribute(String[] arguments) { }

	[CompilerGenerated]
	public String[] get_Arguments() { }

}

