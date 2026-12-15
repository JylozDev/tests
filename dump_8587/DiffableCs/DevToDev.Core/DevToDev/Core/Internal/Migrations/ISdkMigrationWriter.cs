namespace DevToDev.Core.Internal.Migrations;

internal interface ISdkMigrationWriter
{

	public bool IsReadyToWrite(string projectId) { }

	public bool TryWrite(string projectId, DeviceMigrationData deviceMigrationData) { }

}

