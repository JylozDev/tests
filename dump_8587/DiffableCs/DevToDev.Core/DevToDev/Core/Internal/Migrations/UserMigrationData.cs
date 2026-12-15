namespace DevToDev.Core.Internal.Migrations;

internal sealed class UserMigrationData
{
	public string UserId; //Field offset: 0x10
	public string PrevUserId; //Field offset: 0x18
	public long Level; //Field offset: 0x20
	public readonly List<Int64> TutorialSteps; //Field offset: 0x28
	public readonly Dictionary<String, Object> UserCard; //Field offset: 0x30

	public UserMigrationData() { }

}

