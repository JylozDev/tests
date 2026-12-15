namespace DevToDev.Migration.Platform.WSA;

internal class StoragePathProvider : IPlatformStoragePathProvider
{
	private const string STORAGE_NAME = "usersStorage.dat"; //Field offset: 0x0
	private const string DIRECTORY_NAME = "devtodev"; //Field offset: 0x0
	private readonly string unityDataPath; //Field offset: 0x10

	public StoragePathProvider(string unityDataPath) { }

	public override string GetStorageDirectory(string appKey) { }

	public override string GetStorageFullPath(string appKey) { }

}

