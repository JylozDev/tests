namespace Sentry.Unity;

[NullableContext(1)]
public interface IThrottler
{

	public bool ShouldCaptureBreadcrumb(string message, LogType logType) { }

	public bool ShouldCaptureEvent(string message, string stackTrace, LogType logType) { }

	public bool ShouldCaptureException(Exception exception) { }

	public bool ShouldCaptureStructuredLog(string message, LogType logType) { }

}

