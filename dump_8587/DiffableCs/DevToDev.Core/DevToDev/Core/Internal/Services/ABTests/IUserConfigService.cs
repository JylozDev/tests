namespace DevToDev.Core.Internal.Services.ABTests;

internal interface IUserConfigService
{

	public IDictionary<String, Object> DefaultParams
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, Object> get_DefaultParams() { }

	public IDictionary<String, ERemoteConfigSource> GetChangedConfigParams() { }

	public IDictionary<String, RemoteConfigValue> GetConfig() { }

	public IDictionary<String, RemoteConfigValue> GetConfigWithoutTestingExperiment() { }

	public int GetCurrentUserLevel() { }

	public IDictionary<String, RemoteConfigValue> GetTestExperimentConfig(ABTestsExperimentMarkerEntity marker) { }

	public IDictionary<String, Object> GetUserConfig() { }

	public void ResetParametersToDefaults() { }

	public void ResetParametersToLocal() { }

	public void set_DefaultParams(IDictionary<String, Object> value) { }

	public void SetCurrentUserLevel(Nullable<Int32> level) { }

	public bool ToRemoteConfigParameters(ABTestsExperimentMarkerEntity marker = null) { }

}

