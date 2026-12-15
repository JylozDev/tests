namespace Game.Battle.LocationEffects;

public class LocationDebugHitsUpdater : IUpdater
{
	private readonly LocationHitsModel _locationHitsModel; //Field offset: 0x10
	private readonly Vector3 _markerSize; //Field offset: 0x18

	public LocationDebugHitsUpdater(LocationHitsModel locationHitsModel) { }

	public override void Update() { }

}

