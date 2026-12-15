namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityProgressMarkerUpdater : IStoppedUpdater
{
	private readonly AccessEntityModel _accessEntityModel; //Field offset: 0x10
	private readonly LocationBuildingDescription _building; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly ProgressMarkerModel _markerModel; //Field offset: 0x30
	private readonly MarkersModel _markersModel; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40

	public AccessEntityProgressMarkerUpdater(AccessEntityModel accessEntityModel, AccessEntityViewDescription viewDescription, Vector3 markerPosition, LocationBuildingDescription building, BattleModel battleModel, INow now, IRegisterDisposable registerDisposable) { }

	private float GetProgress() { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateVisible(bool isVisible) { }

}

