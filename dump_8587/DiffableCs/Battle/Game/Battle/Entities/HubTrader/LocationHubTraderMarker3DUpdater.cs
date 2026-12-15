namespace Game.Battle.Entities.HubTrader;

public class LocationHubTraderMarker3DUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly Markers3DModel _markersModel; //Field offset: 0x18
	private readonly Marker3DIconModel _markerModel; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public LocationHubTraderMarker3DUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationHubTraderView hubTraderView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

