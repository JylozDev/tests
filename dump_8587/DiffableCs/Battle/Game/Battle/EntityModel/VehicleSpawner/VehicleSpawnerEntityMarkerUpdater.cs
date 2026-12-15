namespace Game.Battle.EntityModel.VehicleSpawner;

public class VehicleSpawnerEntityMarkerUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly Markers3DModel _markersModel; //Field offset: 0x18
	private readonly Marker3DIconModel _markerModel; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public VehicleSpawnerEntityMarkerUpdater(TutorialModel tutorialModel, BattleModel battleModel, VehicleTypeDescription vehicleTypeDescription, VehicleSpawnerView view, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

