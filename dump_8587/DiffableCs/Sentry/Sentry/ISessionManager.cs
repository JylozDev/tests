namespace Sentry;

[NullableContext(2)]
internal interface ISessionManager
{

	public bool IsSessionActive
	{
		 get { } //Length: 0
	}

	public SessionUpdate EndSession(DateTimeOffset timestamp, SessionEndStatus status) { }

	public SessionUpdate EndSession(SessionEndStatus status) { }

	public bool get_IsSessionActive() { }

	public void MarkSessionAsUnhandled() { }

	public void PauseSession() { }

	public SessionUpdate ReportError() { }

	[NullableContext(1)]
	public IReadOnlyList<SessionUpdate> ResumeSession() { }

	public SessionUpdate StartSession() { }

	public SessionUpdate TryRecoverPersistedSession() { }

}

