namespace Game.Battle.Tutorial;

public class PrisonEscapeTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly LocationDescription _locationDescription; //Field offset: 0x18
	private readonly MarkersModel _markersModel; //Field offset: 0x20
	private readonly List<IMarkerModel> _markers; //Field offset: 0x28
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x30
	private readonly List<IMapMarkerModel> _mapMarkers; //Field offset: 0x38
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public PrisonEscapeTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel) { }

	private void CreateMarkers() { }

	private void RemoveMarkers() { }

	public override void Update() { }

}

