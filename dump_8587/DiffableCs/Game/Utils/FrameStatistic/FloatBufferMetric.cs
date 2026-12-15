namespace Utils.FrameStatistic;

public abstract class FloatBufferMetric : MetricBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Single> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <OnCalculate>b__17_0(float a, float b) { }

	}

	internal struct Sample
	{
		public float Value; //Field offset: 0x0
		public float Timestamp; //Field offset: 0x4

	}

	protected readonly List<Sample> _buffer; //Field offset: 0x30
	private readonly List<Single> _scratchBuffer; //Field offset: 0x38
	private string _unit; //Field offset: 0x40
	private float _multiplier; //Field offset: 0x48
	private bool _reverseSort; //Field offset: 0x4C
	private float _valCur; //Field offset: 0x50
	private float _valAvg; //Field offset: 0x54
	private float _valMin; //Field offset: 0x58
	private float _valMax; //Field offset: 0x5C
	private float _valP50; //Field offset: 0x60
	private float _valP99; //Field offset: 0x64
	private float _valP99_9; //Field offset: 0x68
	private int _valCount; //Field offset: 0x6C

	protected FloatBufferMetric(string name, string unit, float mult = 1, bool reverseSort = false) { }

	protected void AddSample(float value) { }

	private float GetPercentileSorted(List<Single> sorted, float p) { }

	public virtual string GetValueFormatted(MetricAggregation aggregation) { }

	protected virtual void OnCalculate() { }

	public virtual void OnReset() { }

}

