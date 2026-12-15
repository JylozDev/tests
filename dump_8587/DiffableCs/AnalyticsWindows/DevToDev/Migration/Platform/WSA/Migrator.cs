namespace DevToDev.Migration.Platform.WSA;

internal class Migrator : IPlatformMigrator
{
	private readonly IPlatformStoragePathProvider pathProvider; //Field offset: 0x10
	private readonly IUserStorageReader reader; //Field offset: 0x18
	private readonly IStorageWriter writer; //Field offset: 0x20
	private readonly IUnPacker unPacker; //Field offset: 0x28
	private readonly IPlatformStorageProvider storageProvider; //Field offset: 0x30

	public Migrator(IPlatformStoragePathProvider pathProvider, IUserStorageReader reader, IStorageWriter writer, IUnPacker unPacker, IPlatformStorageProvider storageProvider) { }

	public override void Migrate(string appKey) { }

}

