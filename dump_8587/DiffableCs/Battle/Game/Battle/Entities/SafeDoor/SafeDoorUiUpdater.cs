namespace Game.Battle.Entities.SafeDoor;

public class SafeDoorUiUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public SafeDoorUiUpdater(GlobalModel globalModel, BattleModel battleModel, SafeDoorViewDescription safeDoorViewDescription, ReadOnlyEnum<LocationBuildingDescription> locationBuildings, NotificationKeys notificationKeys, ChatLocalization chatLocalization, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

