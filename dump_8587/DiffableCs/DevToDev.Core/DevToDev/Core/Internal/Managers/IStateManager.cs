namespace DevToDev.Core.Internal.Managers;

internal interface IStateManager
{

	public bool AreDeviceIdentifiersActive
	{
		 get { } //Length: 0
	}

	public bool IsProjectActive
	{
		 get { } //Length: 0
	}

	public bool IsUserActive
	{
		 get { } //Length: 0
	}

	public string PlatformKey
	{
		 get { } //Length: 0
	}

	public void ActivateDeviceIdentifiers(DeviceIdentifiersEntry identifiers) { }

	public void ActivateProject(ProjectEntry entry) { }

	public void ActivateUser(UserEntry userEntry) { }

	public void ChangeValidStateOfDeviceIdentifiers(bool state) { }

	public bool get_AreDeviceIdentifiersActive() { }

	public bool get_IsProjectActive() { }

	public bool get_IsUserActive() { }

	public string get_PlatformKey() { }

	public DeviceIdentifiersEntry GetActiveDeviceIdentifiers() { }

	public ProjectEntry GetActiveProject() { }

	public UserEntry GetActiveUser() { }

	public ExcludeEvents GetExclude() { }

	public Identifiers GetIdentifiers() { }

	public string GetLocale() { }

	public string GetOsVersion() { }

	public long GetReportMemorySize() { }

	public BackendUserCard GetUserCard() { }

	public Versions GetVersion() { }

	public void SetPlatformKey(string platformKey) { }

	public void UpdateDeviceIdentifiers(long devtodevId, string crossplatformId, long devtodevIdTimeStamp) { }

}

