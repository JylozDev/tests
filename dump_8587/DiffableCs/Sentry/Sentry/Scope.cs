namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class Scope : IEventLike, IHasTags, IHasExtra
{
	[CompilerGenerated]
	private sealed class <GetAllEventProcessors>d__115 : IEnumerable<ISentryEventProcessor>, IEnumerable, IEnumerator<ISentryEventProcessor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISentryEventProcessor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Scope <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<ISentryEventProcessor> <>7__wrap1; //Field offset: 0x30

		private override ISentryEventProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventProcessor>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllEventProcessors>d__115(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ISentryEventProcessor> System.Collections.Generic.IEnumerable<Sentry.Extensibility.ISentryEventProcessor>.GetEnumerator() { }

		[DebuggerHidden]
		private override ISentryEventProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventProcessor>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetAllExceptionProcessors>d__117 : IEnumerable<ISentryEventExceptionProcessor>, IEnumerable, IEnumerator<ISentryEventExceptionProcessor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISentryEventExceptionProcessor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Scope <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<ISentryEventExceptionProcessor> <>7__wrap1; //Field offset: 0x30

		private override ISentryEventExceptionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventExceptionProcessor>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllExceptionProcessors>d__117(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ISentryEventExceptionProcessor> System.Collections.Generic.IEnumerable<Sentry.Extensibility.ISentryEventExceptionProcessor>.GetEnumerator() { }

		[DebuggerHidden]
		private override ISentryEventExceptionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryEventExceptionProcessor>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetAllTransactionProcessors>d__116 : IEnumerable<ISentryTransactionProcessor>, IEnumerable, IEnumerator<ISentryTransactionProcessor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISentryTransactionProcessor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Scope <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<ISentryTransactionProcessor> <>7__wrap1; //Field offset: 0x30

		private override ISentryTransactionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryTransactionProcessor>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllTransactionProcessors>d__116(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ISentryTransactionProcessor> System.Collections.Generic.IEnumerable<Sentry.Extensibility.ISentryTransactionProcessor>.GetEnumerator() { }

		[DebuggerHidden]
		private override ISentryTransactionProcessor System.Collections.Generic.IEnumerator<Sentry.Extensibility.ISentryTransactionProcessor>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly SentryOptions <Options>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Locked>k__BackingField; //Field offset: 0x18
	private readonly object _lastEventIdSync; //Field offset: 0x20
	private SentryId _lastEventId; //Field offset: 0x28
	private readonly object _evaluationSync; //Field offset: 0x38
	private bool _hasEvaluated; //Field offset: 0x40
	private readonly Lazy<ConcurrentBagLite`1<ISentryEventExceptionProcessor>> _lazyExceptionProcessors; //Field offset: 0x48
	private readonly Lazy<ConcurrentBagLite`1<ISentryEventProcessor>> _lazyEventProcessors; //Field offset: 0x50
	private readonly Lazy<ConcurrentBagLite`1<ISentryTransactionProcessor>> _lazyTransactionProcessors; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private EventHandler<Scope> OnEvaluating; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0x68
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0x70
	private readonly SentryContexts _contexts; //Field offset: 0x78
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0x80
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0x98
	[Nullable(2)]
	private string _fallbackTransactionName; //Field offset: 0xA0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly AsyncLocal<ITransactionTracer> _transaction; //Field offset: 0xA8
	[CompilerGenerated]
	private SentryPropagationContext <PropagationContext>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Nullable(2)]
	private SessionUpdate <SessionUpdate>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly SdkVersion <Sdk>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private IReadOnlyList<String> <Fingerprint>k__BackingField; //Field offset: 0xC8
	private readonly ConcurrentQueueLite<Breadcrumb> _breadcrumbs; //Field offset: 0xD0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly ConcurrentDictionary<String, Object> _extra; //Field offset: 0xD8
	private readonly ConcurrentDictionary<String, String> _tags; //Field offset: 0xE0
	private readonly ConcurrentBagLite<SentryAttachment> _attachments; //Field offset: 0xE8
	[Nullable(2)]
	private ISpan _span; //Field offset: 0xF0
	private readonly ReaderWriterLockSlim _transactionLock; //Field offset: 0xF8

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal event EventHandler<Scope> OnEvaluating
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public IReadOnlyCollection<SentryAttachment> Attachments
	{
		 get { } //Length: 8
	}

	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public override SentryContexts Contexts
	{
		 get { } //Length: 5
		 set { } //Length: 30
	}

	[Nullable(2)]
	public override string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public override string Environment
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	internal ConcurrentBagLite<ISentryEventProcessor> EventProcessors
	{
		internal get { } //Length: 68
	}

	internal ConcurrentBagLite<ISentryEventExceptionProcessor> ExceptionProcessors
	{
		internal get { } //Length: 68
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> Fingerprint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal bool HasEvaluated
	{
		internal get { } //Length: 24
	}

	internal SentryId LastEventId
	{
		internal get { } //Length: 162
		internal set { } //Length: 144
	}

	public override Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal bool Locked
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal SentryOptions Options
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal SentryPropagationContext PropagationContext
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(2)]
	public override string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public override SentryRequest Request
	{
		 get { } //Length: 106
		 set { } //Length: 13
	}

	public override SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	internal SessionUpdate SessionUpdate
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	public ISpan Span
	{
		[NullableContext(2)]
		 get { } //Length: 236
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public override IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public ITransactionTracer Transaction
	{
		[NullableContext(2)]
		 get { } //Length: 275
		[NullableContext(2)]
		 set { } //Length: 881
	}

	[Nullable(2)]
	public override string TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 87
		[NullableContext(2)]
		 set { } //Length: 149
	}

	internal ConcurrentBagLite<ISentryTransactionProcessor> TransactionProcessors
	{
		internal get { } //Length: 68
	}

	public override SentryUser User
	{
		 get { } //Length: 230
		 set { } //Length: 205
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal Action<SentryUser> UserChanged
	{
		internal get { } //Length: 103
	}

	[NullableContext(2)]
	public Scope(SentryOptions options) { }

	[NullableContext(2)]
	internal Scope(SentryOptions options, SentryPropagationContext propagationContext) { }

	internal Scope() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void <get_UserChanged>b__41_0(SentryUser user) { }

	[CompilerGenerated]
	internal void add_OnEvaluating(EventHandler<Scope> value) { }

	public void AddAttachment(string filePath, AttachmentType type = 0, string contentType = null) { }

	public void AddAttachment(Byte[] data, string fileName, AttachmentType type = 0, string contentType = null) { }

	public void AddAttachment(Stream stream, string fileName, AttachmentType type = 0, string contentType = null) { }

	public void AddAttachment(SentryAttachment attachment) { }

	public void AddBreadcrumb(Breadcrumb breadcrumb, SentryHint hint) { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public void AddEventProcessor(ISentryEventProcessor processor) { }

	public void AddEventProcessor(Func<SentryEvent, SentryEvent> processor) { }

	public void AddEventProcessors(IEnumerable<ISentryEventProcessor> processors) { }

	public void AddExceptionProcessor(ISentryEventExceptionProcessor processor) { }

	public void AddExceptionProcessors(IEnumerable<ISentryEventExceptionProcessor> processors) { }

	public void AddTransactionProcessor(ISentryTransactionProcessor processor) { }

	public void AddTransactionProcessor(Func<SentryTransaction, SentryTransaction> processor) { }

	public void AddTransactionProcessors(IEnumerable<ISentryTransactionProcessor> processors) { }

	public void Apply(object state) { }

	public void Apply(Scope other) { }

	public void Apply(IEventLike other) { }

	public void Clear() { }

	public void ClearAttachments() { }

	public void ClearBreadcrumbs() { }

	public Scope Clone() { }

	internal void Evaluate() { }

	public IReadOnlyCollection<SentryAttachment> get_Attachments() { }

	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public override SentryContexts get_Contexts() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Distribution() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Environment() { }

	internal ConcurrentBagLite<ISentryEventProcessor> get_EventProcessors() { }

	internal ConcurrentBagLite<ISentryEventExceptionProcessor> get_ExceptionProcessors() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	[CompilerGenerated]
	public override IReadOnlyList<String> get_Fingerprint() { }

	internal bool get_HasEvaluated() { }

	internal SentryId get_LastEventId() { }

	[CompilerGenerated]
	public override Nullable<SentryLevel> get_Level() { }

	[CompilerGenerated]
	internal bool get_Locked() { }

	[CompilerGenerated]
	internal SentryOptions get_Options() { }

	[CompilerGenerated]
	internal SentryPropagationContext get_PropagationContext() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Release() { }

	public override SentryRequest get_Request() { }

	[CompilerGenerated]
	public override SdkVersion get_Sdk() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal SessionUpdate get_SessionUpdate() { }

	[NullableContext(2)]
	public ISpan get_Span() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	[NullableContext(2)]
	public ITransactionTracer get_Transaction() { }

	[NullableContext(2)]
	public override string get_TransactionName() { }

	internal ConcurrentBagLite<ISentryTransactionProcessor> get_TransactionProcessors() { }

	public override SentryUser get_User() { }

	internal Action<SentryUser> get_UserChanged() { }

	[IteratorStateMachine(typeof(<GetAllEventProcessors>d__115))]
	public IEnumerable<ISentryEventProcessor> GetAllEventProcessors() { }

	[IteratorStateMachine(typeof(<GetAllExceptionProcessors>d__117))]
	public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors() { }

	[IteratorStateMachine(typeof(<GetAllTransactionProcessors>d__116))]
	public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors() { }

	[CompilerGenerated]
	internal void remove_OnEvaluating(EventHandler<Scope> value) { }

	[NullableContext(2)]
	internal void ResetTransaction(ITransactionTracer expectedCurrentTransaction) { }

	public override void set_Contexts(SentryContexts value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Distribution(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Environment(string value) { }

	[CompilerGenerated]
	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	internal void set_LastEventId(SentryId value) { }

	[CompilerGenerated]
	public override void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	internal void set_Locked(bool value) { }

	[CompilerGenerated]
	private void set_PropagationContext(SentryPropagationContext value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Release(string value) { }

	public override void set_Request(SentryRequest value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_SessionUpdate(SessionUpdate value) { }

	[NullableContext(2)]
	public void set_Span(ISpan value) { }

	[NullableContext(2)]
	public void set_Transaction(ITransactionTracer value) { }

	[NullableContext(2)]
	public override void set_TransactionName(string value) { }

	public override void set_User(SentryUser value) { }

	public override void SetExtra(string key, object value) { }

	internal void SetPropagationContext(SentryPropagationContext propagationContext) { }

	public override void SetTag(string key, string value) { }

	public override void UnsetTag(string key) { }

}

