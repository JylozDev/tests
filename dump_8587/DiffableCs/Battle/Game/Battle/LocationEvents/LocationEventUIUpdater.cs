namespace Game.Battle.LocationEvents;

public class LocationEventUIUpdater : IUpdater
{
	private readonly CompositeUpdater _updaters; //Field offset: 0x10

	public LocationEventUIUpdater(INow time, QuestEventView questEventView, LocationScreenViewModel locationScreenViewModel, BattleModel battleModel, LocationEventsViewDescription locationEventsViewDescription, LocationEventNotificationView locationEventNotificationView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

