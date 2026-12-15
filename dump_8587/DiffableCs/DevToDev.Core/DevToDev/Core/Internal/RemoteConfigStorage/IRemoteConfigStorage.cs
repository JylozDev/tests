namespace DevToDev.Core.Internal.RemoteConfigStorage;

internal interface IRemoteConfigStorage : IReleasable
{

	public bool CurrentConfigIsUsed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void ActivateNewConfig() { }

	public void ClearLocalConfigs() { }

	public void DeleteActiveConfig() { }

	public void DeleteActiveConfigFiles() { }

	public void DeleteTestExperimentFiles() { }

	public bool get_CurrentConfigIsUsed() { }

	public IDictionary<String, RemoteConfigValue> GetActiveConfig() { }

	public void Initialize(string appId) { }

	public bool IsAlreadyRead() { }

	public void ReadConfig(string userId, bool cacheTestExperiment = false) { }

	public void RemoveInactiveConfigs(String[] usersIds) { }

	public void RenameActiveConfig(string userId, bool isDefault) { }

	public void RenameConfig(string fromUserId, string toUserId) { }

	public void ResetIsReady() { }

	public void set_CurrentConfigIsUsed(bool value) { }

	public void SetCountingType(bool isUserCounting) { }

	public void SetOnCompleteCallback(Action callback) { }

	public void UpdateNewConfig(IDictionary<String, RemoteConfigValue> newConfig) { }

	public void WriteConfig(string userId, bool isDefault, IDictionary<String, RemoteConfigValue> config) { }

	public void WriteConfig(string userId, bool isDefault, IDictionary<String, RemoteConfigValue> config, IDictionary<String, RemoteConfigValue> testConfig) { }

}

