namespace Utils.FrameStatistic;

public class FpsMetric : FloatBufferMetric
{

	public FpsMetric() { }

	protected virtual void OnCollectData(float dt) { }

}

