namespace Utils.FrameStatistic;

[Flags]
public enum MetricAggregation : int
{
	None = 0,
	Current = 1,
	Average = 2,
	Min = 4,
	Max = 8,
	P50 = 16,
	P99 = 32,
	P99_9 = 64,
	Count = 128,
}

