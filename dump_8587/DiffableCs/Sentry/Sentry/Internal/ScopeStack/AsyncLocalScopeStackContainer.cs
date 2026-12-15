namespace Sentry.Internal.ScopeStack;

internal class AsyncLocalScopeStackContainer : IScopeStackContainer
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 0, 1, 1})]
	private readonly AsyncLocal<KeyValuePair`2<Scope, ISentryClient>[]> _asyncLocalScope; //Field offset: 0x10

	[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 1, 1})]
	public override KeyValuePair<Scope, ISentryClient>[] Stack
	{
		 get { } //Length: 68
		 set { } //Length: 83
	}

	public AsyncLocalScopeStackContainer() { }

	public override KeyValuePair<Scope, ISentryClient>[] get_Stack() { }

	public override void set_Stack(KeyValuePair<Scope, ISentryClient>[] value) { }

}

