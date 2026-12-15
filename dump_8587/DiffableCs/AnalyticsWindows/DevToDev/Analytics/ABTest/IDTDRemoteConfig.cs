namespace DevToDev.Analytics.ABTest;

internal interface IDTDRemoteConfig
{

	public double GroupDefinitionWaiting
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void ApplyConfig() { }

	public void CacheTestExperiment() { }

	public double get_GroupDefinitionWaiting() { }

	public void InvalidateActiveConfig() { }

	public void ResetConfig() { }

	public void set_GroupDefinitionWaiting(double value) { }

}

