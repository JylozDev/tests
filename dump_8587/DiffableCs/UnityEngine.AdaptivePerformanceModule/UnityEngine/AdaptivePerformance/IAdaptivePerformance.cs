namespace UnityEngine.AdaptivePerformance;

public interface IAdaptivePerformance
{

	public AdaptivePerformanceIndexer Indexer
	{
		 get { } //Length: 0
	}

	public IPerformanceStatus PerformanceStatus
	{
		 get { } //Length: 0
	}

	public IAdaptivePerformanceSettings Settings
	{
		 get { } //Length: 0
	}

	public IThermalStatus ThermalStatus
	{
		 get { } //Length: 0
	}

	public AdaptivePerformanceIndexer get_Indexer() { }

	public IPerformanceStatus get_PerformanceStatus() { }

	public IAdaptivePerformanceSettings get_Settings() { }

	public IThermalStatus get_ThermalStatus() { }

	public bool SupportedFeature(Feature feature) { }

}

