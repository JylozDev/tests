namespace Models.References.Realm;

[BinarySerializable]
public class RealmSectorsConfig
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<SectorDescription, HashSet`1<SectorDescription>>> <SectorsLazy>k__BackingField; //Field offset: 0x10

	public IReadOnlyDictionary<SectorDescription, HashSet`1<SectorDescription>> Sectors
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<SectorDescription, HashSet`1<SectorDescription>>> SectorsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmSectorsConfig(Lazy<IReadOnlyDictionary`2<SectorDescription, HashSet`1<SectorDescription>>> sectorsLazy) { }

	public IReadOnlyDictionary<SectorDescription, HashSet`1<SectorDescription>> get_Sectors() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<SectorDescription, HashSet`1<SectorDescription>>> get_SectorsLazy() { }

	public IEnumerable<SectorDescription> GetConnectedSectors(SectorDescription sector) { }

	public bool IsConnected(SectorDescription first, SectorDescription second) { }

}

