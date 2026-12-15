namespace System.Diagnostics.Tracing;

public class EventListener : IDisposable
{

	public EventListener() { }

	public override void Dispose() { }

	public void EnableEvents(EventSource eventSource, EventLevel level, EventKeywords matchAnyKeyword) { }

	protected private override void OnEventSourceCreated(EventSource eventSource) { }

	protected private override void OnEventWritten(EventWrittenEventArgs eventData) { }

}

