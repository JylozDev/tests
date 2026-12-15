namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SpanDataExtensions
{

	[Extension]
	public static void SetMeasurement(ISpanData spanData, string name, int value, MeasurementUnit unit = null) { }

	[Extension]
	public static void SetMeasurement(ISpanData spanData, string name, long value, MeasurementUnit unit = null) { }

	[CLSCompliant(False)]
	[Extension]
	public static void SetMeasurement(ISpanData spanData, string name, ulong value, MeasurementUnit unit = null) { }

	[Extension]
	public static void SetMeasurement(ISpanData spanData, string name, double value, MeasurementUnit unit = null) { }

}

