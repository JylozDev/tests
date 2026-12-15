namespace DevToDev.Core.Internal.Backends.Responses.Report;

internal class FailureReportResult : BaseReportResult
{
	[CompilerGenerated]
	private readonly int <StatusCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <StatusCodeDescription>k__BackingField; //Field offset: 0x18

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public string StatusCodeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FailureReportResult(int statusCode, string statusCodeDescription) { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public string get_StatusCodeDescription() { }

}

