namespace DevToDev.Core.External.Modules.ABTests;

internal interface IABTestsModule
{

	public IDictionary<String, Object> DefaultParams
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public double GroupDefinitionWaiting
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsCacheTestExperimentRequested
	{
		 get { } //Length: 0
	}

	public bool IsTestExperimentActive
	{
		 get { } //Length: 0
	}

	public Action<ERemoteConfigChangeResult, Error> OnRemoteConfigChange
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action OnRemoteConfigDeleteExperiment
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action OnRemoteConfigPrepare
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action<ERemoteConfigReceiveResult> OnRemoteConfigReceive
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action<IDictionary`2<String, ERemoteConfigSource>> OnRemoteConfigUpdate
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public double RemoteConfigWaiting
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, Object> RemoteParams
	{
		 get { } //Length: 0
	}

	public bool ToInit
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Task ApplyConfig() { }

	public void CacheTestExperiment() { }

	public void ClearUpdatedKeys() { }

	public IDictionary<String, Object> get_DefaultParams() { }

	public double get_GroupDefinitionWaiting() { }

	public bool get_IsCacheTestExperimentRequested() { }

	public bool get_IsTestExperimentActive() { }

	public Action<ERemoteConfigChangeResult, Error> get_OnRemoteConfigChange() { }

	public Action get_OnRemoteConfigDeleteExperiment() { }

	public Action get_OnRemoteConfigPrepare() { }

	public Action<ERemoteConfigReceiveResult> get_OnRemoteConfigReceive() { }

	public Action<IDictionary`2<String, ERemoteConfigSource>> get_OnRemoteConfigUpdate() { }

	public double get_RemoteConfigWaiting() { }

	public IDictionary<String, Object> get_RemoteParams() { }

	public bool get_ToInit() { }

	public IDictionary<String, ERemoteConfigSource> GetChangedConfigParams() { }

	public IDictionary<String, RemoteConfigValue> GetConfig() { }

	public IDictionary<String, RemoteConfigValue> GetConfigWithoutTestingExperiment() { }

	public IDictionary<String, RemoteConfigValue> GetTestExperimentConfig() { }

	public Task InitModule() { }

	public Task InvalidateActiveConfig() { }

	public Task ResetActiveConfigData() { }

	public Task ResetConfig() { }

	public void set_DefaultParams(IDictionary<String, Object> value) { }

	public void set_GroupDefinitionWaiting(double value) { }

	public void set_OnRemoteConfigChange(Action<ERemoteConfigChangeResult, Error> value) { }

	public void set_OnRemoteConfigDeleteExperiment(Action value) { }

	public void set_OnRemoteConfigPrepare(Action value) { }

	public void set_OnRemoteConfigReceive(Action<ERemoteConfigReceiveResult> value) { }

	public void set_OnRemoteConfigUpdate(Action<IDictionary`2<String, ERemoteConfigSource>> value) { }

	public void set_RemoteConfigWaiting(double value) { }

	public void set_ToInit(bool value) { }

	public void SetCurrentUserLevel(Nullable<Int32> level) { }

}

