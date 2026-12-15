namespace Epic.OnlineServices.Metrics;

public sealed class MetricsInterface : Handle
{
	public const int BEGINPLAYERSESSION_API_LATEST = 1; //Field offset: 0x0
	public const int ENDPLAYERSESSION_API_LATEST = 1; //Field offset: 0x0

	public MetricsInterface() { }

	public MetricsInterface(IntPtr innerHandle) { }

	public Result BeginPlayerSession(ref BeginPlayerSessionOptions options) { }

	public Result EndPlayerSession(ref EndPlayerSessionOptions options) { }

}

