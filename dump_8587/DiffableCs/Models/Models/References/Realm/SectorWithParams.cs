namespace Models.References.Realm;

[BinarySerializable]
public class SectorWithParams
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public TierDescription tier; //Field offset: 0x10
		public IReadOnlyDictionary<SettlementDescription, LocationDescription> locations; //Field offset: 0x18
		public IReadOnlyDictionary<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>> buildings; //Field offset: 0x20
		public SectorDescription sector; //Field offset: 0x28

		public <>c__DisplayClass9_0() { }

		internal TierDescription <New>b__0() { }

		internal IReadOnlyDictionary<SettlementDescription, LocationDescription> <New>b__1() { }

		internal IReadOnlyDictionary<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>> <New>b__2() { }

		internal SectorDescription <New>b__3() { }

	}

	[CompilerGenerated]
	private readonly Func<SectorDescription> <SectorFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SectorParams <SectorParams>k__BackingField; //Field offset: 0x18

	public SectorDescription Sector
	{
		 get { } //Length: 37
	}

	public Func<SectorDescription> SectorFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorParams SectorParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorWithParams(Func<SectorDescription> sectorFunc, SectorParams sectorParams) { }

	public SectorDescription get_Sector() { }

	[CompilerGenerated]
	public Func<SectorDescription> get_SectorFunc() { }

	[CompilerGenerated]
	public SectorParams get_SectorParams() { }

	public static SectorWithParams New(SectorDescription sector, TierDescription tier, bool isEnabled, float buyerSectorModifier, IReadOnlyDictionary<SettlementDescription, LocationDescription> locations, IReadOnlyDictionary<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>> buildings) { }

}

