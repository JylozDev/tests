namespace Game.Realm.Map.HomeMarker;

public class RealmAdditionalMarkersUpdater : IUpdater
{
	private class MarkerCollection
	{
		public readonly List<Int32> Members; //Field offset: 0x10
		public bool HasTax; //Field offset: 0x18
		public bool HasPlot; //Field offset: 0x19

		public bool HasMarker
		{
			 get { } //Length: 75
		}

		public MarkerCollection() { }

		public bool get_HasMarker() { }

	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x18
	private readonly RealmModel _realmModel; //Field offset: 0x20
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x28
	private readonly RealmGridView _gridView; //Field offset: 0x30
	private readonly Camera _camera; //Field offset: 0x38
	private readonly RectTransform _rectCanvas; //Field offset: 0x40
	private readonly RectTransform _parent; //Field offset: 0x48
	private readonly IComponentInstantiateContent<RealmAdditionalMarkersView> _membersMarkerView; //Field offset: 0x50
	private readonly SettlementOwnersModel _settlementOwnersModel; //Field offset: 0x58
	private readonly ISetNow _now; //Field offset: 0x60
	private readonly ConcurrentBag<MarkerCollection> _markersPool; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sector", "settlement"})]
	private readonly Dictionary<ValueTuple`2<SectorDescription, SettlementDescription>, MarkerCollection> _sectorMarkers; //Field offset: 0x70
	private readonly List<IDisposableContent`1<RealmAdditionalMarkersView>> _markersContent; //Field offset: 0x78
	private readonly ClanModel _clanModel; //Field offset: 0x80
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x88
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x90

	public RealmAdditionalMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView gridView, Camera camera, RectTransform rectCanvas, RectTransform parent, IComponentInstantiateContent<RealmAdditionalMarkersView> membersMarkerView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	private void ClearData() { }

	private MarkerCollection GetMarkersInSettlement(ValueTuple<SectorDescription, SettlementDescription> settlementInSector) { }

	public override void Update() { }

	private void UpdateData() { }

	private bool UpdatePartyMembers(RealmAdditionalMarkersView view, MarkerCollection markers) { }

	private void UpdateSectorMarker(SectorDescription sector, SettlementDescription settlement, int index, out RealmAdditionalMarkersView view) { }

	private void UpdateSpacers(RealmAdditionalMarkersView view, MarkerCollection markers, bool hasTaxMarker, bool hasMembersMarker) { }

	private bool UpdateTax(RealmAdditionalMarkersView view, MarkerCollection markers) { }

	private void UpdateView() { }

}

