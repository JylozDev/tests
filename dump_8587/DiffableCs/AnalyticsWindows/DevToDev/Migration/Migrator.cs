namespace DevToDev.Migration;

internal abstract class Migrator
{
	protected readonly IUserStorageReader UserStorageReader; //Field offset: 0x10
	protected readonly IUnPacker UnPacker; //Field offset: 0x18
	protected IPlatformStoragePathProvider UserStoragePathProvider; //Field offset: 0x20
	protected IPlatformStorageProvider PlatformStorageProvider; //Field offset: 0x28
	protected IPlatformMigrator PlatformMigrator; //Field offset: 0x30

	protected Migrator() { }

	public void Migrate(string appKey) { }

}

