namespace UnityEngine.AdaptivePerformance;

public interface IDevicePerformanceControl
{

	public int CpuLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int GpuLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int MaxCpuPerformanceLevel
	{
		 get { } //Length: 0
	}

	public int MaxGpuPerformanceLevel
	{
		 get { } //Length: 0
	}

	public int get_CpuLevel() { }

	public int get_GpuLevel() { }

	public int get_MaxCpuPerformanceLevel() { }

	public int get_MaxGpuPerformanceLevel() { }

	public void set_CpuLevel(int value) { }

	public void set_GpuLevel(int value) { }

}

