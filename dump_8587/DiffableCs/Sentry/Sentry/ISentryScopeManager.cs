namespace Sentry;

[NullableContext(1)]
public interface ISentryScopeManager
{

	public void BindClient(ISentryClient client) { }

	public void ConfigureScope(Action<Scope> configureScope) { }

	public void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	public Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	public IDisposable PushScope() { }

	public IDisposable PushScope(TState state) { }

	public void SetTag(string key, string value) { }

	public void UnsetTag(string key) { }

}

