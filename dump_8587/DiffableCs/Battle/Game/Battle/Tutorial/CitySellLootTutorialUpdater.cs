namespace Game.Battle.Tutorial;

public class CitySellLootTutorialUpdater : IUpdater
{
	private readonly Vector3 _markerOffset; //Field offset: 0x10
	private readonly TutorialModel _tutorialModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private readonly List<IMarkerModel> _markers; //Field offset: 0x38
	private readonly List<IMapMarkerModel> _mapMarkers; //Field offset: 0x40
	private float _activationTs; //Field offset: 0x48
	private bool _isActive; //Field offset: 0x4C

	public CitySellLootTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel) { }

	private void CreateMarkers() { }

	private void RemoveMarkers() { }

	public override void Update() { }

}

