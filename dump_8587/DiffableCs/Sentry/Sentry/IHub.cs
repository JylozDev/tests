namespace Sentry;

[NullableContext(1)]
public interface IHub : ISentryClient, ISentryScopeManager
{

	public bool IsSessionActive
	{
		 get { } //Length: 0
	}

	public SentryId LastEventId
	{
		 get { } //Length: 0
	}

	public SentryStructuredLogger Logger
	{
		 get { } //Length: 0
	}

	public SentryMetricEmitter Metrics
	{
		 get { } //Length: 0
	}

	public void BindException(Exception exception, ISpan span) { }

	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	public SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[NullableContext(2)]
	public TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	[NullableContext(2)]
	public TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	public void EndSession(SessionEndStatus status = 0) { }

	public bool get_IsSessionActive() { }

	public SentryId get_LastEventId() { }

	public SentryStructuredLogger get_Logger() { }

	public SentryMetricEmitter get_Metrics() { }

	[NullableContext(2)]
	public BaggageHeader GetBaggage() { }

	[NullableContext(2)]
	public ISpan GetSpan() { }

	[NullableContext(2)]
	public SentryTraceHeader GetTraceHeader() { }

	[NullableContext(2)]
	public W3CTraceparentHeader GetTraceparentHeader() { }

	public void PauseSession() { }

	public void ResumeSession() { }

	public void StartSession() { }

	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

}

