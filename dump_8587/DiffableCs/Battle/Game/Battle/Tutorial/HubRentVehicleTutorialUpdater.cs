namespace Game.Battle.Tutorial;

public class HubRentVehicleTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x20
	private readonly List<IMarkerModel> _markers; //Field offset: 0x28
	private readonly List<IMapMarkerModel> _mapMarkers; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38

	public HubRentVehicleTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel) { }

	private void CreateMarkers() { }

	private void RemoveMarkers() { }

	public override void Update() { }

}

