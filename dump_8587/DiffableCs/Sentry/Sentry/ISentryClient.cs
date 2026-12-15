namespace Sentry;

[NullableContext(1)]
public interface ISentryClient
{

	public bool IsEnabled
	{
		 get { } //Length: 0
	}

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> configureMonitorOptions = null) { }

	public bool CaptureEnvelope(Envelope envelope) { }

	[NullableContext(2)]
	public SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	[NullableContext(2)]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	public void CaptureSession(SessionUpdate sessionUpdate) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public void CaptureTransaction(SentryTransaction transaction) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public Task FlushAsync(TimeSpan timeout) { }

	public bool get_IsEnabled() { }

}

