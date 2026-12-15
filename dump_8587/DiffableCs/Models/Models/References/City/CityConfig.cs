namespace Models.References.City;

[BinarySerializable]
public class CityConfig
{
	[CompilerGenerated]
	private readonly int <MaxSectorsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxSectorSettlementsCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Func<SectorDescription> <CentralSectorFunc>k__BackingField; //Field offset: 0x18

	public SectorDescription CentralSector
	{
		 get { } //Length: 37
	}

	public Func<SectorDescription> CentralSectorFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxSectorsCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxSectorSettlementsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CityConfig(int maxSectorsCount, int maxSectorSettlementsCount, Func<SectorDescription> centralSectorFunc) { }

	public SectorDescription get_CentralSector() { }

	[CompilerGenerated]
	public Func<SectorDescription> get_CentralSectorFunc() { }

	[CompilerGenerated]
	public int get_MaxSectorsCount() { }

	[CompilerGenerated]
	public int get_MaxSectorSettlementsCount() { }

	public bool IsCentralSector(SectorDescription sector) { }

}

