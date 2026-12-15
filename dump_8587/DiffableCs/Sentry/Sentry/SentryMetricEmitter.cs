namespace Sentry;

public abstract class SentryMetricEmitter
{
	[Nullable(1)]
	internal const string ObsoleteStringUnitForwardCompatibility = "Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred."; //Field offset: 0x0

	 SentryMetricEmitter() { }

	abstract void CaptureMetric(SentryMetricType type, string name, T value, string unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	abstract void CaptureMetric(SentryMetricType type, string name, T value, string unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	abstract void CaptureMetric(SentryMetric<T> metric) { }

	[NullableContext(1)]
	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock) { }

	[NullableContext(1)]
	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	public void EmitCounter(string name, T value) { }

	public void EmitCounter(string name, T value, Scope scope) { }

	public void EmitCounter(string name, T value, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	public void EmitCounter(string name, T value, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	public void EmitDistribution(string name, T value, MeasurementUnit unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution(string name, T value, string unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	public void EmitDistribution(string name, T value, MeasurementUnit unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution(string name, T value, string unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	public void EmitDistribution(string name, T value, MeasurementUnit unit, Scope scope) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution(string name, T value, string unit, Scope scope) { }

	public void EmitDistribution(string name, T value, Scope scope) { }

	public void EmitDistribution(string name, T value, MeasurementUnit unit) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution(string name, T value, string unit) { }

	public void EmitDistribution(string name, T value) { }

	public void EmitGauge(string name, T value) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge(string name, T value, string unit) { }

	public void EmitGauge(string name, T value, MeasurementUnit unit) { }

	public void EmitGauge(string name, T value, Scope scope) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge(string name, T value, string unit, Scope scope) { }

	public void EmitGauge(string name, T value, MeasurementUnit unit, Scope scope) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge(string name, T value, string unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	public void EmitGauge(string name, T value, MeasurementUnit unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge(string name, T value, string unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	public void EmitGauge(string name, T value, MeasurementUnit unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope = null) { }

	protected private abstract void Flush() { }

}

