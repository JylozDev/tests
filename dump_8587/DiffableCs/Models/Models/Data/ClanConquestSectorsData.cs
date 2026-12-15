namespace Models.Data;

public class ClanConquestSectorsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SectorDescription, ClanConquestSectorData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ClanConquestSectorData <.ctor>b__0_0(SectorDescription _) { }

	}

	[CompilerGenerated]
	private readonly MigrationVersionData <MigrationVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<SectorDescription, ClanConquestSectorData> <Sectors>k__BackingField; //Field offset: 0x28

	public MigrationVersionData MigrationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<SectorDescription, ClanConquestSectorData> Sectors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanConquestSectorsData() { }

	[CompilerGenerated]
	public MigrationVersionData get_MigrationVersion() { }

	[CompilerGenerated]
	public ReferenceMapData<SectorDescription, ClanConquestSectorData> get_Sectors() { }

}

