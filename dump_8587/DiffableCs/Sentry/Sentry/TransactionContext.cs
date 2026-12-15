namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class TransactionContext : SpanContext, ITransactionContext, ITraceContext
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Nullable<Boolean> <IsParentSampled>k__BackingField; //Field offset: 0x6C

	public override Nullable<Boolean> IsParentSampled
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public TransactionContext(string name, string operation, Nullable<SpanId> spanId = null, Nullable<SpanId> parentSpanId = null, Nullable<SentryId> traceId = null, string description = "", Nullable<SpanStatus> status = null, Nullable<Boolean> isSampled = null, Nullable<Boolean> isParentSampled = null, TransactionNameSource nameSource = 0) { }

	internal TransactionContext(string name, string operation, SentryTraceHeader traceHeader) { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsParentSampled() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override TransactionNameSource get_NameSource() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NameSource(TransactionNameSource value) { }

}

