namespace Game.Battle.Entities.Door.Updaters;

public class LocationDoorEntityViewUpdater : IStoppedUpdater
{
	private readonly IStoppedUpdater _updater; //Field offset: 0x10

	public LocationDoorEntityViewUpdater(LocationDoorEntityModel entityModel, DoorEntityView doorEntityView, BattleModel battleModel, DoorViewDescription doorViewDescription, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent) { }

	public override void Stop() { }

	public override void Update() { }

}

