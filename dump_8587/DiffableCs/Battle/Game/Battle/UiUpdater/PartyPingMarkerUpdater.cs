namespace Game.Battle.UiUpdater;

public class PartyPingMarkerUpdater : IUpdater
{
	private readonly PartyMemberModel _slot; //Field offset: 0x10
	private readonly IMarkersModel _markersModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private long _oldTs; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40
	private IMarkerModel _markerModel; //Field offset: 0x48

	public PartyPingMarkerUpdater(PartyMemberModel slot, IMarkersModel markersModel, MarkerViewDescriptions markerViewDescriptions, IBattleEntitiesModel battleEntitiesModel, INow now, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

