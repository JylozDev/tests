namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public sealed class TransactionTracer : IBaseTracer, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, TransactionTracer> <>9__151_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <Finish>b__151_0(Scope scope, TransactionTracer transactionTracer) { }

	}

	[Nullable(0)]
	private class LastActiveSpanTracker
	{
		private readonly object _lock; //Field offset: 0x10
		private readonly Lazy<Stack`1<ISpan>> _trackedSpans; //Field offset: 0x18

		private Stack<ISpan> TrackedSpans
		{
			private get { } //Length: 68
		}

		public LastActiveSpanTracker() { }

		public void Clear() { }

		private Stack<ISpan> get_TrackedSpans() { }

		[NullableContext(2)]
		public ISpan PeekActive() { }

		public void Push(ISpan span) { }

	}

	private readonly IHub _hub; //Field offset: 0x10
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x18
	[Nullable(2)]
	private readonly Timer _idleTimer; //Field offset: 0x20
	private readonly SentryStopwatch _stopwatch; //Field offset: 0x28
	private InterlockedBoolean _hasFinished; //Field offset: 0x40
	private InterlockedBoolean _cancelIdleTimeout; //Field offset: 0x44
	private readonly Instrumenter _instrumenter; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<Boolean> <IsParentSampled>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[Nullable(2)]
	private string <Platform>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<Double> <SampleRate>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<Double> <SampleRand>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0xD8
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0xE0
	private readonly SentryContexts _contexts; //Field offset: 0xE8
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0xF0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private SdkVersion <Sdk>k__BackingField; //Field offset: 0x100
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<String> _fingerprint; //Field offset: 0x108
	private readonly ConcurrentBagLite<Breadcrumb> _breadcrumbs; //Field offset: 0x110
	private readonly ConcurrentDictionary<String, String> _tags; //Field offset: 0x118
	private readonly ConcurrentBagLite<ISpan> _spans; //Field offset: 0x120
	private readonly ConcurrentDictionary<String, Measurement> _measurements; //Field offset: 0x128
	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary; //Field offset: 0x130
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfiler <TransactionProfiler>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private bool <IsSentryRequest>k__BackingField; //Field offset: 0x148
	private readonly LastActiveSpanTracker _activeSpanTracker; //Field offset: 0x150

	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public override SentryContexts Contexts
	{
		 get { } //Length: 8
		 set { } //Length: 33
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public override IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 42
	}

	[Nullable(2)]
	public override string Description
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public override string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
	}

	[Nullable(2)]
	internal DynamicSamplingContext DynamicSamplingContext
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	public internal override Nullable<DateTimeOffset> EndTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		internal set { } //Length: 24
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

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Obsolete("Use Data")]
	public override IReadOnlyDictionary<String, Object> Extra
	{
		 get { } //Length: 42
	}

	public override IReadOnlyList<String> Fingerprint
	{
		 get { } //Length: 72
		 set { } //Length: 19
	}

	internal bool HasMetrics
	{
		internal get { } //Length: 71
	}

	public override bool IsFinished
	{
		 get { } //Length: 53
	}

	public override Nullable<Boolean> IsParentSampled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override Nullable<Boolean> IsSampled
	{
		 get { } //Length: 68
	}

	internal bool IsSentryRequest
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public override Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override IReadOnlyDictionary<String, Measurement> Measurements
	{
		 get { } //Length: 8
	}

	internal MetricsSummaryAggregator MetricsSummary
	{
		internal get { } //Length: 71
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override string Operation
	{
		 get { } //Length: 42
		 set { } //Length: 59
	}

	[Nullable(2)]
	public internal override string Origin
	{
		[NullableContext(2)]
		 get { } //Length: 42
		[NullableContext(2)]
		internal set { } //Length: 57
	}

	public override Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[Nullable(2)]
	public override string Platform
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	[Nullable(2)]
	public override string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public override SentryRequest Request
	{
		 get { } //Length: 115
		 set { } //Length: 19
	}

	internal Nullable<Double> SampleRand
	{
		[CompilerGenerated]
		internal get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	public internal Nullable<Double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	public internal override SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	private override bool Sentry.IBaseTracer.IsOtelInstrumenter
	{
		private get { } //Length: 8
	}

	[Nullable(2)]
	private override string Sentry.IEventLike.TransactionName
	{
		[NullableContext(2)]
		private get { } //Length: 5
		[NullableContext(2)]
		private set { } //Length: 91
	}

	public private override SpanId SpanId
	{
		 get { } //Length: 42
		private set { } //Length: 48
	}

	public override IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 8
	}

	public internal override DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	public override Nullable<SpanStatus> Status
	{
		 get { } //Length: 42
		 set { } //Length: 48
	}

	public override IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 8
	}

	public private override SentryId TraceId
	{
		 get { } //Length: 54
		private set { } //Length: 51
	}

	[Nullable(2)]
	internal ITransactionProfiler TransactionProfiler
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	public override SentryUser User
	{
		 get { } //Length: 115
		 set { } //Length: 19
	}

	internal TransactionTracer(IHub hub, string name, string operation, TransactionNameSource nameSource = 0) { }

	public TransactionTracer(IHub hub, ITransactionContext context) { }

	internal TransactionTracer(IHub hub, ITransactionContext context, Nullable<TimeSpan> idleTimeout = null) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private void <.ctor>b__138_0(object state) { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	private void AddChildSpan(SpanTracer span) { }

	public override void Dispose() { }

	public override void Finish(Exception exception) { }

	public override void Finish(Exception exception, SpanStatus status) { }

	public override void Finish(SpanStatus status) { }

	public override void Finish() { }

	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public override SentryContexts get_Contexts() { }

	public override IReadOnlyDictionary<String, Object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Description() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Distribution() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal DynamicSamplingContext get_DynamicSamplingContext() { }

	[CompilerGenerated]
	public override Nullable<DateTimeOffset> get_EndTimestamp() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Environment() { }

	public override IReadOnlyDictionary<String, Object> get_Extra() { }

	public override IReadOnlyList<String> get_Fingerprint() { }

	internal bool get_HasMetrics() { }

	public override bool get_IsFinished() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsParentSampled() { }

	public override Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	internal bool get_IsSentryRequest() { }

	[CompilerGenerated]
	public override Nullable<SentryLevel> get_Level() { }

	public override IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	internal MetricsSummaryAggregator get_MetricsSummary() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override TransactionNameSource get_NameSource() { }

	public override string get_Operation() { }

	[NullableContext(2)]
	public override string get_Origin() { }

	[CompilerGenerated]
	public override Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Platform() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override string get_Release() { }

	public override SentryRequest get_Request() { }

	[CompilerGenerated]
	internal Nullable<Double> get_SampleRand() { }

	[CompilerGenerated]
	public Nullable<Double> get_SampleRate() { }

	[CompilerGenerated]
	public override SdkVersion get_Sdk() { }

	public override SpanId get_SpanId() { }

	public override IReadOnlyCollection<ISpan> get_Spans() { }

	[CompilerGenerated]
	public override DateTimeOffset get_StartTimestamp() { }

	public override Nullable<SpanStatus> get_Status() { }

	public override IReadOnlyDictionary<String, String> get_Tags() { }

	public override SentryId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfiler get_TransactionProfiler() { }

	public override SentryUser get_User() { }

	[NullableContext(2)]
	public override ISpan GetLastActiveSpan() { }

	public override SentryTraceHeader GetTraceHeader() { }

	private void ReleaseSpans() { }

	private override bool Sentry.IBaseTracer.get_IsOtelInstrumenter() { }

	[NullableContext(2)]
	private override string Sentry.IEventLike.get_TransactionName() { }

	[NullableContext(2)]
	private override void Sentry.IEventLike.set_TransactionName(string value) { }

	public override void set_Contexts(SentryContexts value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Description(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Distribution(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_DynamicSamplingContext(DynamicSamplingContext value) { }

	[CompilerGenerated]
	internal void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Environment(string value) { }

	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	[CompilerGenerated]
	public override void set_IsParentSampled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	internal void set_IsSentryRequest(bool value) { }

	[CompilerGenerated]
	public override void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	public override void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NameSource(TransactionNameSource value) { }

	public override void set_Operation(string value) { }

	[NullableContext(2)]
	internal void set_Origin(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Platform(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Release(string value) { }

	public override void set_Request(SentryRequest value) { }

	[CompilerGenerated]
	internal void set_SampleRand(Nullable<Double> value) { }

	[CompilerGenerated]
	internal void set_SampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	internal void set_Sdk(SdkVersion value) { }

	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	internal void set_StartTimestamp(DateTimeOffset value) { }

	public override void set_Status(Nullable<SpanStatus> value) { }

	private void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_TransactionProfiler(ITransactionProfiler value) { }

	public override void set_User(SentryUser value) { }

	public override void SetData(string key, object value) { }

	[Obsolete("Use SetData")]
	public override void SetExtra(string key, object value) { }

	public override void SetMeasurement(string name, Measurement measurement) { }

	public override void SetTag(string key, string value) { }

	internal ISpan StartChild(Nullable<SpanId> spanId, SpanId parentSpanId, string operation, Instrumenter instrumenter = 0) { }

	public override ISpan StartChild(string operation) { }

	public override void UnsetTag(string key) { }

}

