namespace Game.Battle.EntityModel.SafeDoor;

public class SafeDoorEntityUpdater : IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x10

	public SafeDoorEntityUpdater(SafeDoorModel safeDoorModel, LocationBuildingDescription buildingDescription, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BuildingResetTimeModel resetTimeModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

