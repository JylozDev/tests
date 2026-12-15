namespace Game.Battle.Markers;

public class OwnPlotMarkerUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly RegionUserSettlementModel _regionUserSettlementModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly MarkersModel _markersModel; //Field offset: 0x28
	private readonly PartyModel _partyModel; //Field offset: 0x30
	private readonly SettlementModel _settlementModel; //Field offset: 0x38
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x40
	private IMarkerModel _markerModel; //Field offset: 0x48
	private Vector3 _plotPosition; //Field offset: 0x50
	private bool _hasParty; //Field offset: 0x5C
	private bool _wasSelfSettlement; //Field offset: 0x5D

	public OwnPlotMarkerUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, MarkersModel markersModel, SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private bool TryGetPlayerPlotSlotModel(out PlotSlotModel plotSlotModel) { }

	public override void Update() { }

}

