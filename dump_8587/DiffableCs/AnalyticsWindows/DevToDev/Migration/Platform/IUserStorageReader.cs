namespace DevToDev.Migration.Platform;

internal interface IUserStorageReader
{

	public UserStorageMigrationData Read(string json) { }

}

