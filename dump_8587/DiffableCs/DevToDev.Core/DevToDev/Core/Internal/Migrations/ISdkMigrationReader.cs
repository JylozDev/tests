namespace DevToDev.Core.Internal.Migrations;

internal interface ISdkMigrationReader
{

	public Task<Boolean> IsReadyToRead(string appKey) { }

	public Task<DeviceMigrationData> TryRead(string appKey) { }

}

