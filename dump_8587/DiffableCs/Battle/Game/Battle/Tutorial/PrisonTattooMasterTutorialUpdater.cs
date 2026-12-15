namespace Game.Battle.Tutorial;

public class PrisonTattooMasterTutorialUpdater : IUpdater
{
	private readonly Vector3 _markerOffset; //Field offset: 0x10
	private readonly Dictionary<TutorialStepDescription, TutorialStepDescription> _nextSteps; //Field offset: 0x20
	private readonly TutorialModel _tutorialModel; //Field offset: 0x28
	private readonly TalkDialogModel _talkDialogModel; //Field offset: 0x30
	private readonly LocationDescription _locationDescription; //Field offset: 0x38
	private readonly MarkersModel _markersModel; //Field offset: 0x40
	private readonly List<IMarkerModel> _markers; //Field offset: 0x48
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x50
	private readonly List<IMapMarkerModel> _mapMarkers; //Field offset: 0x58
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x60
	private bool _hasMarkers; //Field offset: 0x68

	public PrisonTattooMasterTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel) { }

	private void CreateMarkers() { }

	private void RemoveMarkers() { }

	public override void Update() { }

	private void UpdateStepsFromTalkDialog() { }

}

