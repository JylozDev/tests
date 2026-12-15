namespace Mono.Data.Sqlite;

public sealed class SqliteFactory : DbProviderFactory, IServiceProvider
{
	public static readonly SqliteFactory Instance; //Field offset: 0x0
	private static Type _dbProviderServicesType; //Field offset: 0x8
	private static object _sqliteServices; //Field offset: 0x10

	private static SqliteFactory() { }

	public SqliteFactory() { }

	private object GetSQLiteProviderServicesInstance() { }

	private override object System.IServiceProvider.GetService(Type serviceType) { }

}

