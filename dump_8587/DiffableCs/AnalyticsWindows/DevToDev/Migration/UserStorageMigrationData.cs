namespace DevToDev.Migration;

internal class UserStorageMigrationData
{
	public string deviceId; //Field offset: 0x10
	public bool isCheater; //Field offset: 0x18
	public int level; //Field offset: 0x1C
	public string prevDeviceId; //Field offset: 0x20
	public string prevUserId; //Field offset: 0x28
	public bool trackingAvailable; //Field offset: 0x30
	public String[] transactionIds; //Field offset: 0x38
	public Int32[] tutorCompletedSteps; //Field offset: 0x40
	public Dictionary<String, Object> userCard; //Field offset: 0x48
	public string userId; //Field offset: 0x50

	public UserStorageMigrationData() { }

}

