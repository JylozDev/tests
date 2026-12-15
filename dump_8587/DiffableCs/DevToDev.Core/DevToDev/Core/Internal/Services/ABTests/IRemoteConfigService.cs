namespace DevToDev.Core.Internal.Services.ABTests;

internal interface IRemoteConfigService
{

	public bool ActiveExperimentIsExpired() { }

	public void ApplyABTestConfig(RemoteConfigJson remoteConfig) { }

	public void ApplyExperiments(ABTestsExperimentJson[] remoteExperiments) { }

	public RemoteConfigDiff ApplyNewRemoteParameters(RemoteConfigJson json) { }

	public void ClearUpdatedKeys() { }

	public void ClearVersion() { }

	public void CreateExperimentState() { }

	public void DeleteActiveConfig() { }

	public void DeleteExpiredExperiments() { }

	public void DeleteInactiveExperimentsState(Int64[] userId) { }

	public Nullable<Int64> GetABTestsProjectVersion() { }

	public String[] GetActiveExperimentParameterKeys() { }

	public String[] GetActualRemoteDefaultKeys() { }

	public String[] GetExperimentParameterKeys(long experimentId) { }

	public Nullable<Int64> GetLastSavedRemoteVersion() { }

	public Nullable<Int64> GetRemoteParametersVersion() { }

	public bool GetResetConfigState() { }

	public ABTestsUserPropertiesEntity GetUserProperties() { }

	public bool HasNotAppliedRemoteParameters() { }

	public void InvalidateActiveConfig() { }

	public void MarkAsRefused(Int64[] experimentIds) { }

	public void PrepareInitialState() { }

	public void ResetParametersVersion() { }

	public void SaveUpdatedKeys(IDictionary<String, ERemoteConfigSource> keys) { }

	public void SetResetConfigState(bool flag) { }

	public RemoteConfigDiff UpdateCurrentRemoteParameters(RemoteConfigJson json) { }

}

