namespace DevToDev.Core.Internal.Migrations;

internal sealed class DeviceMigrationData
{
	public string DeviceId; //Field offset: 0x10
	public string PrevDeviceId; //Field offset: 0x18
	public bool TrackingDisabled; //Field offset: 0x20
	public string ActiveUserId; //Field offset: 0x28
	public readonly List<String> TransactionIds; //Field offset: 0x30
	public readonly List<UserMigrationData> Users; //Field offset: 0x38

	public DeviceMigrationData() { }

}

