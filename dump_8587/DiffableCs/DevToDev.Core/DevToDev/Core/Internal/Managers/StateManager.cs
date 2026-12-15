namespace DevToDev.Core.Internal.Managers;

internal sealed class StateManager : IStateManager
{
	private DeviceIdentifiersEntry activeDeviceIdentifiers; //Field offset: 0x10
	private ProjectEntry activeProject; //Field offset: 0x18
	private UserEntry activeUser; //Field offset: 0x20
	private string platformKey; //Field offset: 0x28
	private IDeviceProvider deviceProvider; //Field offset: 0x30

	public override bool AreDeviceIdentifiersActive
	{
		 get { } //Length: 9
	}

	public override bool IsProjectActive
	{
		 get { } //Length: 9
	}

	public override bool IsUserActive
	{
		 get { } //Length: 9
	}

	public override string PlatformKey
	{
		 get { } //Length: 5
	}

	public StateManager(IDeviceProvider deviceProvider) { }

	public override void ActivateDeviceIdentifiers(DeviceIdentifiersEntry identifiers) { }

	public override void ActivateProject(ProjectEntry entry) { }

	public override void ActivateUser(UserEntry entry) { }

	private void AssertThatDeviceIdentifiersAreActive() { }

	private void AssertThatProjectIsActive() { }

	private void AssertThatUserIsActive() { }

	public override void ChangeValidStateOfDeviceIdentifiers(bool state) { }

	public override bool get_AreDeviceIdentifiersActive() { }

	public override bool get_IsProjectActive() { }

	public override bool get_IsUserActive() { }

	public override string get_PlatformKey() { }

	public override DeviceIdentifiersEntry GetActiveDeviceIdentifiers() { }

	public override ProjectEntry GetActiveProject() { }

	public override UserEntry GetActiveUser() { }

	public override ExcludeEvents GetExclude() { }

	public override Identifiers GetIdentifiers() { }

	public override string GetLocale() { }

	public override string GetOsVersion() { }

	public override long GetReportMemorySize() { }

	public override BackendUserCard GetUserCard() { }

	public override Versions GetVersion() { }

	public override void SetPlatformKey(string platformKey) { }

	public override void UpdateDeviceIdentifiers(long devtodevId, string crossplatformId, long devtodevIdTimeStamp) { }

}

