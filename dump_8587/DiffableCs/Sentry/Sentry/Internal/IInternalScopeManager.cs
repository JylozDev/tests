namespace Sentry.Internal;

[NullableContext(1)]
internal interface IInternalScopeManager : ISentryScopeManager, IDisposable
{

	public IScopeStackContainer ScopeStackContainer
	{
		 get { } //Length: 0
	}

	public IScopeStackContainer get_ScopeStackContainer() { }

	public KeyValuePair<Scope, ISentryClient> GetCurrent() { }

	public void RestoreScope(Scope savedScope) { }

}

