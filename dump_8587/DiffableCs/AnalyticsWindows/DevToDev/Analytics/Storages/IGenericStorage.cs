namespace DevToDev.Analytics.Storages;

internal interface IGenericStorage
{

	public string GetFolderPath(string appKey) { }

	public Byte[] Load(string folderName, string fileName) { }

	public void Save(string folderName, string fileName, Byte[] data) { }

}

