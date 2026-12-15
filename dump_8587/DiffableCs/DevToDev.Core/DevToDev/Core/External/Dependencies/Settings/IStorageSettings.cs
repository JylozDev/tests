namespace DevToDev.Core.External.Dependencies.Settings;

internal interface IStorageSettings
{

	public string GetDatabaseFolderPath(string appKey) { }

	public string GetDatabasePath(string appKey) { }

	public Task<Boolean> IsDatabaseExist(string appKey) { }

	public Task<String> PrepareDatabaseConnectionString(string appKey) { }

}

