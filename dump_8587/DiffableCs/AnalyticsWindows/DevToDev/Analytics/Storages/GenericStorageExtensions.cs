namespace DevToDev.Analytics.Storages;

[Extension]
internal static class GenericStorageExtensions
{
	private static readonly JsonSerializerSettings Settings; //Field offset: 0x0

	private static GenericStorageExtensions() { }

	[Extension]
	public static T LoadObject(IGenericStorage storage, string folderName, string fileName) { }

	[Extension]
	public static void SaveObject(IGenericStorage storage, string appKey, string userId, T obj) { }

}

