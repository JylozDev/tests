namespace Game.Battle.LocationEvents;

public class LocationEventNotificationPanelUpdater : IUpdater
{
	private readonly QuestEventView _questView; //Field offset: 0x10
	private readonly LocationEventModel _locationEventModel; //Field offset: 0x18
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x20
	private readonly LocationEventsViewDescription _locationEventsViewDescription; //Field offset: 0x28
	private readonly LocationEventNotificationView _locationEventNotificationView; //Field offset: 0x30
	private readonly INow _time; //Field offset: 0x38
	private long _prevNotificationTime; //Field offset: 0x40
	private bool _isShowing; //Field offset: 0x48
	private bool _isPreparing; //Field offset: 0x49
	private LocationEventDescription _currentDescription; //Field offset: 0x50

	public LocationEventNotificationPanelUpdater(INow time, QuestEventView questView, LocationEventModel locationEventModel, LocationScreenViewModel locationScreenViewModel, LocationEventsViewDescription locationEventsViewDescription, LocationEventNotificationView locationEventNotificationView) { }

	private void SetCustomEventParams() { }

	private bool TryGetMapBuildingDescription(LocationBuildingDescription description, out MapBuildingDescription mapBuildingDescription) { }

	public override void Update() { }

}

