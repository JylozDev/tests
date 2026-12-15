namespace Game.Battle;

public class LocationBorderExitSnackbarUpdater : IUpdater
{
	private const float _minCoordinate = 0; //Field offset: 0x0
	private readonly LocationBorderExitSnackbarView _locationBorderExitSnackbarView; //Field offset: 0x10
	private readonly ExitZoneViewDescriptions _exitZoneViewDescriptions; //Field offset: 0x18
	private readonly IPositionModel _playerPositionModel; //Field offset: 0x20
	private readonly float _rightBorderCoordinate; //Field offset: 0x28
	private readonly float _leftBorderCoordinate; //Field offset: 0x2C
	private readonly float _topBorderCoordinate; //Field offset: 0x30
	private readonly float _botBorderCoordinate; //Field offset: 0x34
	private bool _isVisible; //Field offset: 0x38

	public LocationBorderExitSnackbarUpdater(LocationBorderExitDescription locationBorderExitDescription, IPositionModel playerPositionModel, ExitZoneViewDescriptions exitZoneViewDescriptions, LocationBorderExitSnackbarView locationBorderExitSnackbarView) { }

	private bool GetIsVisible(float minDistance) { }

	private float GetMinDistanceToBorder() { }

	public override void Update() { }

}

