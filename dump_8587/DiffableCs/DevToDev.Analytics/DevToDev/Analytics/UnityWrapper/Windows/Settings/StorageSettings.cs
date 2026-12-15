namespace DevToDev.Analytics.UnityWrapper.Windows.Settings;

internal class StorageSettings : IStorageSettings
{

	public StorageSettings() { }

	public override string GetDatabaseFolderPath(string appKey) { }

	public override string GetDatabasePath(string appKey) { }

	public override Task<Boolean> IsDatabaseExist(string appKey) { }

	public override Task<String> PrepareDatabaseConnectionString(string appKey) { }

}

