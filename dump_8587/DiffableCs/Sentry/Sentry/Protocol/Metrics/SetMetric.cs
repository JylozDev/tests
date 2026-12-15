namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class SetMetric : Metric
{
	private readonly HashSet<Int32> _value; //Field offset: 0x58

	public IReadOnlyCollection<Int32> Value
	{
		 get { } //Length: 5
	}

	public SetMetric() { }

	public SetMetric(string key, int value, Nullable<MeasurementUnit> unit = null, IDictionary<String, String> tags = null, Nullable<DateTimeOffset> timestamp = null) { }

	public virtual void Add(double value) { }

	public IReadOnlyCollection<Int32> get_Value() { }

	protected virtual IEnumerable<IConvertible> SerializedStatsdValues() { }

	protected virtual void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

