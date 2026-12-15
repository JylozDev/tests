namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class MetricsSummaryAggregator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public MetricType ty; //Field offset: 0x10
		[Nullable(0)]
		public string key; //Field offset: 0x18
		public double value; //Field offset: 0x20
		public Nullable<MeasurementUnit> unit; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, String> tags; //Field offset: 0x40

		public <>c__DisplayClass5_0() { }

		internal SpanMetric <Add>b__0(string _) { }

		internal SpanMetric <Add>b__1(string _, SpanMetric metric) { }

	}

	[CompilerGenerated]
	private readonly Lazy<ConcurrentDictionary`2<String, SpanMetric>> <LazyMeasurements>k__BackingField; //Field offset: 0x10

	private Lazy<ConcurrentDictionary`2<String, SpanMetric>> LazyMeasurements
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal ConcurrentDictionary<String, SpanMetric> Measurements
	{
		internal get { } //Length: 68
	}

	public MetricsSummaryAggregator() { }

	public void Add(MetricType ty, string key, double value = 1, Nullable<MeasurementUnit> unit = null, IDictionary<String, String> tags = null) { }

	[CompilerGenerated]
	private Lazy<ConcurrentDictionary`2<String, SpanMetric>> get_LazyMeasurements() { }

	internal ConcurrentDictionary<String, SpanMetric> get_Measurements() { }

}

