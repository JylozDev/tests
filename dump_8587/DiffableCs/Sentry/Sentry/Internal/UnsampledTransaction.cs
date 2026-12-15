namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnsampledTransaction : NoOpTransaction
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, UnsampledTransaction> <>9__38_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <Finish>b__38_0(Scope scope, UnsampledTransaction transactionTracer) { }

	}

	private readonly ConcurrentBagLite<ISpan> _spans; //Field offset: 0x18
	private readonly IHub _hub; //Field offset: 0x20
	private readonly ITransactionContext _context; //Field offset: 0x28
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x30
	private InterlockedBoolean _isFinished; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Nullable<Double> <SampleRate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Double> <SampleRand>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<DiscardReason> <DiscardReason>k__BackingField; //Field offset: 0x68

	public Nullable<DiscardReason> DiscardReason
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	[Nullable(2)]
	internal DynamicSamplingContext DynamicSamplingContext
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 13
	}

	public virtual bool IsFinished
	{
		 get { } //Length: 25
	}

	public virtual Nullable<Boolean> IsSampled
	{
		 get { } //Length: 68
	}

	public virtual string Name
	{
		 get { } //Length: 70
		 set { } //Length: 3
	}

	public virtual string Operation
	{
		 get { } //Length: 73
		 set { } //Length: 3
	}

	public Nullable<Double> SampleRand
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual SpanId SpanId
	{
		 get { } //Length: 181
	}

	public virtual IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 5
	}

	public virtual SentryId TraceId
	{
		 get { } //Length: 207
	}

	public UnsampledTransaction(IHub hub, ITransactionContext context) { }

	public virtual void Finish(Exception exception) { }

	public virtual void Finish(Exception exception, SpanStatus status) { }

	public virtual void Finish(SpanStatus status) { }

	public virtual void Finish() { }

	[CompilerGenerated]
	public Nullable<DiscardReason> get_DiscardReason() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal DynamicSamplingContext get_DynamicSamplingContext() { }

	public virtual bool get_IsFinished() { }

	public virtual Nullable<Boolean> get_IsSampled() { }

	public virtual string get_Name() { }

	public virtual string get_Operation() { }

	[CompilerGenerated]
	public Nullable<Double> get_SampleRand() { }

	[CompilerGenerated]
	public Nullable<Double> get_SampleRate() { }

	public virtual SpanId get_SpanId() { }

	public virtual IReadOnlyCollection<ISpan> get_Spans() { }

	public virtual SentryId get_TraceId() { }

	public virtual SentryTraceHeader GetTraceHeader() { }

	private void ReleaseSpans() { }

	[CompilerGenerated]
	public void set_DiscardReason(Nullable<DiscardReason> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_DynamicSamplingContext(DynamicSamplingContext value) { }

	public virtual void set_Name(string value) { }

	public virtual void set_Operation(string value) { }

	[CompilerGenerated]
	public void set_SampleRand(Nullable<Double> value) { }

	[CompilerGenerated]
	public void set_SampleRate(Nullable<Double> value) { }

	public ISpan StartChild(string operation, SpanId spanId) { }

	public virtual ISpan StartChild(string operation) { }

}

