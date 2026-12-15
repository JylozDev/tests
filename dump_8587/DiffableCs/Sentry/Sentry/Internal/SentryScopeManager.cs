namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class SentryScopeManager : IInternalScopeManager, ISentryScopeManager, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x10
		[Nullable(0)]
		public ISentryClient rootClient; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal KeyValuePair<Scope, ISentryClient>[] <.ctor>b__0() { }

	}

	[Nullable(0)]
	private sealed class ScopeSnapshot : IDisposable
	{
		private readonly SentryOptions _options; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		private readonly KeyValuePair<Scope, ISentryClient>[] _snapshot; //Field offset: 0x18
		private readonly SentryScopeManager _scopeManager; //Field offset: 0x20

		public ScopeSnapshot(SentryOptions options, KeyValuePair<Scope, ISentryClient>[] snapshot, SentryScopeManager scopeManager) { }

		public override void Dispose() { }

	}

	[CompilerGenerated]
	private readonly IScopeStackContainer <ScopeStackContainer>k__BackingField; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private readonly Func<KeyValuePair`2<Scope, ISentryClient>[]> <NewStack>k__BackingField; //Field offset: 0x20

	private bool IsGlobalMode
	{
		private get { } //Length: 117
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	private Func<KeyValuePair`2<Scope, ISentryClient>[]> NewStack
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private KeyValuePair<Scope, ISentryClient>[] ScopeAndClientStack
	{
		private get { } //Length: 250
		private set { } //Length: 88
	}

	public override IScopeStackContainer ScopeStackContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SentryScopeManager(SentryOptions options, ISentryClient rootClient) { }

	[NullableContext(2)]
	public override void BindClient(ISentryClient client) { }

	public override void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	public override void ConfigureScope(Action<Scope> configureScope) { }

	public override Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	public override Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	public override void Dispose() { }

	private bool get_IsGlobalMode() { }

	[CompilerGenerated]
	private Func<KeyValuePair`2<Scope, ISentryClient>[]> get_NewStack() { }

	private KeyValuePair<Scope, ISentryClient>[] get_ScopeAndClientStack() { }

	[CompilerGenerated]
	public override IScopeStackContainer get_ScopeStackContainer() { }

	public override KeyValuePair<Scope, ISentryClient> GetCurrent() { }

	public override IDisposable PushScope() { }

	[NullableContext(2)]
	public override IDisposable PushScope(TState state) { }

	public override void RestoreScope(Scope savedScope) { }

	private void set_ScopeAndClientStack(KeyValuePair<Scope, ISentryClient>[] value) { }

	public override void SetTag(string key, string value) { }

	public override void UnsetTag(string key) { }

}

