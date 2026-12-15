namespace UnityEngine.AdaptivePerformance;

internal class CpuTimeProvider
{
	private FrameTiming[] m_FrameTimings; //Field offset: 0x10

	public float CpuFrameTime
	{
		 get { } //Length: 196
	}

	public CpuTimeProvider() { }

	public float get_CpuFrameTime() { }

	protected override uint GetLatestTimings() { }

	public void Measure() { }

}

