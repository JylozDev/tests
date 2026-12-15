namespace Game.Realm.Map.HomeMarker;

public class RealmHomeMarkersUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public RealmHomeMarkersUpdater <>4__this; //Field offset: 0x10
		public int markerIndex; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <AddSelectUpdater>b__0() { }

	}

	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly RealmModel _realmModel; //Field offset: 0x20
	private readonly RealmMapMarkersModel _markersModel; //Field offset: 0x28
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x30
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x38
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x40
	private readonly RealmGridView _gridView; //Field offset: 0x48
	private readonly Transform _markersParent; //Field offset: 0x50
	private readonly IComponentInstantiateContent<RealmHomeMarkerView> _homeMarkerView; //Field offset: 0x58
	private readonly List<IUpdater> _selectUpdaters; //Field offset: 0x60
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sectorDescription", "settlementDescription", "hasPlayerHome", "members"})]
	private readonly Dictionary<ValueTuple`2<SectorDescription, SettlementDescription>, ValueTuple`2<Boolean, List`1<Int32>>> _markersData; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sectorDescription", "settlementDescription"})]
	private readonly HashSet<ValueTuple`2<SectorDescription, SettlementDescription>> _unusedMarkers; //Field offset: 0x70

	public RealmHomeMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView gridView, Transform markersParent, IComponentInstantiateContent<RealmHomeMarkerView> homeMarkerView, IRegisterDisposable registerDisposable) { }

	private void AddSelectUpdater(int markerIndex, RealmHomeMarkerView markerView) { }

	private void Dispose() { }

	private RealmHomeMarkerView GetMarkerView(SectorDescription sectorDescription, SettlementDescription settlementDescription, int markerIndex) { }

	private void OnSelect(int markerIndex) { }

	public override void Update() { }

	private void UpdateData() { }

	private void UpdateView() { }

}

