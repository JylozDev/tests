namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnsampledSpan : NoOpSpan
{
	[CompilerGenerated]
	private UnsampledTransaction <transaction>P; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x20

	public virtual Nullable<Boolean> IsSampled
	{
		 get { } //Length: 68
	}

	public virtual SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal UnsampledTransaction Transaction
	{
		internal get { } //Length: 5
	}

	public UnsampledSpan(UnsampledTransaction transaction, Nullable<SpanId> spanId = null) { }

	public virtual Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	public virtual SpanId get_SpanId() { }

	internal UnsampledTransaction get_Transaction() { }

	public virtual SentryTraceHeader GetTraceHeader() { }

	public virtual ISpan StartChild(string operation) { }

}

