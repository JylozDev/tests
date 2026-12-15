namespace Tripolygon.UModeler.Loggings.Appenders;

public sealed class UnityLogAppender : ILogAppender
{
	private static readonly MethodInfo debugMethod; //Field offset: 0x0
	private static readonly MethodInfo errorMethod; //Field offset: 0x8
	private static readonly MethodInfo warningMethod; //Field offset: 0x10
	private readonly string projectPath; //Field offset: 0x10

	public static bool CanSupport
	{
		 get { } //Length: 204
	}

	private static UnityLogAppender() { }

	public UnityLogAppender(string projectPath) { }

	public static bool get_CanSupport() { }

	private static string GetExceptionString(string text, string projectPath) { }

	private static MethodInfo GetMethodInfo(UMLogLevel logLevel) { }

	private static string GetString(string text, string projectPath) { }

	private static void PrintExceptionInfo(UMLogInfo logInfo, AppendContext appendContext, string projectPath) { }

	private static void PrintLogInfo(UMLogInfo logInfo, AppendContext appendContext, string projectPath) { }

	private override void Tripolygon.UModeler.Loggings.ILogAppender.Append(UMLogInfo logInfo, AppendContext appendContext) { }

}

