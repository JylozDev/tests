namespace Game.Battle.LocationEvents;

public class LocationEventsUpdater : IUpdater
{
	private readonly Dictionary<LocationEventViewDescription, Int64> _endLocationEventNotificationsPool; //Field offset: 0x10
	private readonly LocationEventModel _locationEventModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x28
	private readonly IBattleData _battleData; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly LocationDescription _locationDescription; //Field offset: 0x50
	private readonly LocationEventsViewDescription _locationEventsViewDescription; //Field offset: 0x58
	private readonly INow _time; //Field offset: 0x60
	private PlayerRoleDescription _currentPlayerRole; //Field offset: 0x68
	private IRegisterDisposable _takeCargoEventDisposable; //Field offset: 0x70
	private IUpdater _updater; //Field offset: 0x78

	public LocationEventsUpdater(LocationEventModel locationEventModel, BattleScreenContent battleScreenContent, BattleModel battleModel, ITargetSubsystem targetSubsystem, GlobalNotificationModel globalNotificationModel, IBattleData battleData, IBattleEntitiesModel battleEntitiesModel, LocationDescription locationDescription, LocationEventsViewDescription locationEventsViewDescription, INow time) { }

	private void ClearEvent() { }

	private MapMarkerType GetEventMarker(LocationEventData eventData) { }

	private LocationEventData GetLocationEventData(PlayerRoleDescription role) { }

	private void SetupCustomEventSettings(LocationEventData eventData) { }

	private void TryCreateNotification(bool clearEvent = false) { }

	public override void Update() { }

	private void UpdateEventPositions(LocationEventData eventData) { }

	private void UpdateModelByPlayerRole(LocationEventData currentData) { }

}

