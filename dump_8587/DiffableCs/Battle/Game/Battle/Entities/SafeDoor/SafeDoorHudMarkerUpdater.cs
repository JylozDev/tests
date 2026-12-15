namespace Game.Battle.Entities.SafeDoor;

public class SafeDoorHudMarkerUpdater : IUpdater
{
	private readonly MarkersModel _markersModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly LocationSafeDoorModel _locationSafeDoorModel; //Field offset: 0x20
	private readonly Vector3 _locationBuildingPosition; //Field offset: 0x28
	private readonly AABB _buildingAABB; //Field offset: 0x34
	private IMarkerModel _markerModel; //Field offset: 0x50

	private bool HasMarker
	{
		private get { } //Length: 9
	}

	public SafeDoorHudMarkerUpdater(BattleModel battleModel, LocationBuildingDescription buildingDescription, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private bool get_HasMarker() { }

	public override void Update() { }

}

