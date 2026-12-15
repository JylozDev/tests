namespace Game.Global;

public class RealmInfoModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<SectorDescription, RealmClanConquestSectorData>, SectorDescription> <>9__4_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<SectorDescription, RealmClanConquestSectorData>, ClanConquestSectorModel> <>9__4_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal SectorDescription <get_Sectors>b__4_0(KeyValuePair<SectorDescription, RealmClanConquestSectorData> v) { }

		internal ClanConquestSectorModel <get_Sectors>b__4_1(KeyValuePair<SectorDescription, RealmClanConquestSectorData> v) { }

	}

	private readonly RealmInfoData _realmInfoData; //Field offset: 0x10
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IData <RealmInfoData>k__BackingField; //Field offset: 0x20

	public RealmChatMessagesData Chat
	{
		 get { } //Length: 27
	}

	public LastCreatedRealmsData LastCreatedRealms
	{
		 get { } //Length: 27
	}

	public IData RealmInfoData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<SectorDescription, ClanConquestSectorModel> Sectors
	{
		 get { } //Length: 483
	}

	public RealmInfoModel(RealmInfoData realmInfoData, IRealmInfoSourceModel realmInfoSourceModel) { }

	public RealmChatMessagesData get_Chat() { }

	public LastCreatedRealmsData get_LastCreatedRealms() { }

	[CompilerGenerated]
	public IData get_RealmInfoData() { }

	public Dictionary<SectorDescription, ClanConquestSectorModel> get_Sectors() { }

	public int GetPopulationAmount(SectorDescription sector, SettlementDescription settlement) { }

	public bool HasAnyOwners(SectorDescription sector) { }

	public bool HasOwner(SectorDescription sector, SettlementDescription settlement) { }

	public bool TryGetClanConquestObjectModel(ClanConquestObjectTypeDescription objectType, out RealmClanConquestObjectData data) { }

	public bool TryGetClanConquestSectorModel(SectorDescription sector, out ClanConquestSectorModel sectorModel) { }

	public bool TryGetSettlementName(SectorDescription sector, SettlementDescription settlement, out string settlementName) { }

}

