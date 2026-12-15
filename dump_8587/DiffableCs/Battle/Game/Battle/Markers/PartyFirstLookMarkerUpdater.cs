namespace Game.Battle.Markers;

public class PartyFirstLookMarkerUpdater : FirstLookMarkerUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x68
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x70

	public PartyFirstLookMarkerUpdater(BattleModel battleModel, MarkerViewDescriptions markerViewDescriptions, Vector3 position, HashSet<Collider> targetColliders, Marker markerType, PartyModel partyModel, IRegisterDisposable registerDisposable) { }

	protected virtual IFirstLookMarkerModel CreateMarkerModel(Vector3 position, HashSet<Collider> targetColliders, Marker markerType) { }

}

