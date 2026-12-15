namespace Game.Global.PlayerPrefsFile;

public class TaxCollectionPrefsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettlementDescription, TimestampData> <>9__6_1; //Field offset: 0x8
		public static Func<SectorDescription, ReferenceMapData`2<SettlementDescription, TimestampData>> <>9__6_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal ReferenceMapData<SettlementDescription, TimestampData> <.ctor>b__6_0(SectorDescription _) { }

		internal TimestampData <.ctor>b__6_1(SettlementDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<SectorDescription, ReferenceMapData`2<SettlementDescription, TimestampData>> <TaxSettlementCooldownEndTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TimestampData <TaxClanCooldownEndTs>k__BackingField; //Field offset: 0x28

	public TimestampData TaxClanCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<SectorDescription, ReferenceMapData`2<SettlementDescription, TimestampData>> TaxSettlementCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TaxCollectionPrefsData() { }

	[CompilerGenerated]
	public TimestampData get_TaxClanCooldownEndTs() { }

	[CompilerGenerated]
	public ReferenceMapData<SectorDescription, ReferenceMapData`2<SettlementDescription, TimestampData>> get_TaxSettlementCooldownEndTs() { }

}

