namespace DevToDev.Analytics.ABTest.Platform.Windows;

internal class PlatformRemoteConfig : IDTDRemoteConfig
{

	public Dictionary<String, Object> Defaults
	{
		 get { } //Length: 140
		 set { } //Length: 73
	}

	public override double GroupDefinitionWaiting
	{
		 get { } //Length: 64
		 set { } //Length: 80
	}

	public PlatformRemoteConfig() { }

	public override void ApplyConfig() { }

	public override void CacheTestExperiment() { }

	public Dictionary<String, Object> get_Defaults() { }

	public override double get_GroupDefinitionWaiting() { }

	public override void InvalidateActiveConfig() { }

	public override void ResetConfig() { }

	public void set_Defaults(Dictionary<String, Object> value) { }

	public override void set_GroupDefinitionWaiting(double value) { }

}

