namespace Utils.FrameStatistic;

public abstract class MetricBase
{
	[SerializeField]
	private string _label; //Field offset: 0x10
	[Range(0.1, 120)]
	[SerializeField]
	protected float _sampleDuration; //Field offset: 0x18
	[SerializeField]
	private MetricAggregation _aggregations; //Field offset: 0x1C
	private float _timer; //Field offset: 0x20
	private string _cachedString; //Field offset: 0x28

	public MetricAggregation Aggregations
	{
		 get { } //Length: 4
	}

	public string Label
	{
		 get { } //Length: 5
	}

	protected MetricBase(string name) { }

	public void Calculate() { }

	public override void Cleanup() { }

	public MetricAggregation get_Aggregations() { }

	public string get_Label() { }

	public abstract string GetValueFormatted(MetricAggregation type) { }

	public override void Initialize() { }

	protected abstract void OnCalculate() { }

	protected abstract void OnCollectData(float dt) { }

	public abstract void OnReset() { }

	public void Tick(float dt) { }

}

