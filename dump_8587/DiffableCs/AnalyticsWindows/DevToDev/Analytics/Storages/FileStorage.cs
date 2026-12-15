namespace DevToDev.Analytics.Storages;

internal class FileStorage : IGenericStorage
{
	private static readonly object globalLock; //Field offset: 0x0
	private static readonly Dictionary<String, Object> fileLocks; //Field offset: 0x8

	private static FileStorage() { }

	public FileStorage() { }

	private string GetFilePath(string appKey, string userId) { }

	public override string GetFolderPath(string appKey) { }

	private static object GetLock(string filePath) { }

	public override Byte[] Load(string folderName, string fileName) { }

	public override void Save(string folderName, string fileName, Byte[] data) { }

}

