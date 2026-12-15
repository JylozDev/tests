namespace DevToDev.Core.Internal.Migrations;

internal interface ISdkMigration : IReleasable
{

	public Task TryMigrateSdk(string appKey) { }

}

