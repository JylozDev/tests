namespace DevToDev.Migration.Platform;

internal interface IStorageWriter
{

	public void Write(string outputPath, UserStorageMigrationData data) { }

}

