namespace Utils.FrameStatistic;

public abstract class ProfilerMetricBase : FloatBufferMetric
{
	private ProfilerRecorder _recorder; //Field offset: 0x70
	private readonly ProfilerCategory _category; //Field offset: 0x78
	private readonly string _statName; //Field offset: 0x80

	protected ProfilerMetricBase(string name, ProfilerCategory category, string statName, float multiplier = 1, string units = " ms") { }

	public virtual void Cleanup() { }

	public virtual void Initialize() { }

	protected virtual void OnCollectData(float dt) { }

	public virtual void OnReset() { }

}

