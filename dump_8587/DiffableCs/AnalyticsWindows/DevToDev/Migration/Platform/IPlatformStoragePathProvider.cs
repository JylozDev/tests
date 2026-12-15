namespace DevToDev.Migration.Platform;

internal interface IPlatformStoragePathProvider
{

	public string GetStorageDirectory(string appKey) { }

	public string GetStorageFullPath(string appKey) { }

}

