namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Parameter (2048))]
[DebuggerNonUserCode]
[Description("https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.callerargumentexpressionattribute")]
[ExcludeFromCodeCoverage]
internal sealed class CallerArgumentExpressionAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <ParameterName>k__BackingField; //Field offset: 0x10

	public string ParameterName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CallerArgumentExpressionAttribute(string parameterName) { }

	[CompilerGenerated]
	public string get_ParameterName() { }

}

