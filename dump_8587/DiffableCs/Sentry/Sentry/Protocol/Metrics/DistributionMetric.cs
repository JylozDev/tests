namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class DistributionMetric : Metric
{
	private readonly List<Double> _value; //Field offset: 0x58

	public IReadOnlyList<Double> Value
	{
		 get { } //Length: 5
	}

	public DistributionMetric() { }

	public DistributionMetric(string key, double value, Nullable<MeasurementUnit> unit = null, IDictionary<String, String> tags = null, Nullable<DateTimeOffset> timestamp = null) { }

	public virtual void Add(double value) { }

	public IReadOnlyList<Double> get_Value() { }

	protected virtual IEnumerable<IConvertible> SerializedStatsdValues() { }

	protected virtual void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

