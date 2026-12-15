namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public class DisabledHub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	public static readonly DisabledHub Instance; //Field offset: 0x0

	public override bool IsEnabled
	{
		 get { } //Length: 3
	}

	public override bool IsSessionActive
	{
		 get { } //Length: 3
	}

	public override SentryId LastEventId
	{
		 get { } //Length: 91
	}

	public override SentryStructuredLogger Logger
	{
		 get { } //Length: 137
	}

	public override SentryMetricEmitter Metrics
	{
		 get { } //Length: 137
	}

	private static DisabledHub() { }

	private DisabledHub() { }

	public override void BindClient(ISentryClient client) { }

	public override void BindException(Exception exception, ISpan span) { }

	public override SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> configureMonitorOptions = null) { }

	public override bool CaptureEnvelope(Envelope envelope) { }

	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	public override SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	public override SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[NullableContext(2)]
	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	public override void CaptureTransaction(SentryTransaction transaction) { }

	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public override void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	public override void ConfigureScope(Action<Scope> configureScope) { }

	public override Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	public override Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[NullableContext(2)]
	public override TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[NullableContext(2)]
	public override TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	public override void Dispose() { }

	public override void EndSession(SessionEndStatus status = 0) { }

	public override Task FlushAsync(TimeSpan timeout) { }

	public override bool get_IsEnabled() { }

	public override bool get_IsSessionActive() { }

	public override SentryId get_LastEventId() { }

	public override SentryStructuredLogger get_Logger() { }

	public override SentryMetricEmitter get_Metrics() { }

	[NullableContext(2)]
	public override BaggageHeader GetBaggage() { }

	[NullableContext(2)]
	public override ISpan GetSpan() { }

	[NullableContext(2)]
	public override SentryTraceHeader GetTraceHeader() { }

	[NullableContext(2)]
	public override W3CTraceparentHeader GetTraceparentHeader() { }

	public override void PauseSession() { }

	public override IDisposable PushScope(TState state) { }

	public override IDisposable PushScope() { }

	public override void ResumeSession() { }

	public override void SetTag(string key, string value) { }

	public override void StartSession() { }

	public override ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

	public override void UnsetTag(string key) { }

}

