namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class HubExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 0, 0})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"breadcrumb", "hint"})]
		public static Action<Scope, ValueTuple`2<Breadcrumb, SentryHint>> <>9__7_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Scope> <>9__9_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Scope> <>9__10_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <AddBreadcrumb>b__7_0(Scope s, ValueTuple<Breadcrumb, SentryHint> arg) { }

		internal void <LockScope>b__9_0(Scope s) { }

		internal void <UnlockScope>b__10_0(Scope s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public ITransactionTracer transaction; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal void <GetTransaction>b__0(Scope scope) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public Scope current; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal void <GetScope>b__0(Scope scope) { }

	}

	[NullableContext(0)]
	private sealed class LockedScope : IDisposable
	{
		[Nullable(1)]
		private readonly IDisposable _scope; //Field offset: 0x10

		[NullableContext(1)]
		public LockedScope(IHub hub) { }

		public override void Dispose() { }

	}


	[Extension]
	public static void AddBreadcrumb(IHub hub, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[NullableContext(2)]
	public static void AddBreadcrumb(IHub hub, ISystemClock clock, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[Extension]
	public static void AddBreadcrumb(IHub hub, Breadcrumb breadcrumb, SentryHint hint = null) { }

	[Extension]
	public static SentryId CaptureException(IHub hub, Exception ex, Action<Scope> configureScope) { }

	[Extension]
	internal static SentryId CaptureExceptionInternal(IHub hub, Exception ex) { }

	[Extension]
	public static SentryId CaptureFeedback(IHub hub, SentryFeedback feedback, Action<Scope> configureScope, SentryHint hint = null) { }

	[Extension]
	public static SentryId CaptureMessage(IHub hub, string message, Action<Scope> configureScope, SentryLevel level = 1) { }

	[Extension]
	internal static Scope GetScope(IHub hub) { }

	[Extension]
	internal static void GetTraceIdAndSpanId(IHub hub, out SentryId traceId, out Nullable<SpanId>& spanId) { }

	[Extension]
	internal static ITransactionTracer GetTransaction(IHub hub) { }

	[Extension]
	internal static ITransactionTracer GetTransactionIfSampled(IHub hub) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	public static void LockScope(IHub hub) { }

	[Extension]
	public static IDisposable PushAndLockScope(IHub hub) { }

	[Extension]
	public static ISpan StartSpan(IHub hub, string operation, string description) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation, SentryTraceHeader traceHeader) { }

	[Extension]
	internal static ITransactionTracer StartTransaction(IHub hub, ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation, string description) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, string name, string operation) { }

	[Extension]
	public static ITransactionTracer StartTransaction(IHub hub, ITransactionContext context) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	public static void UnlockScope(IHub hub) { }

}

