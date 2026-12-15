namespace Game.Battle.Entities.Building.RefillAmmo;

public class BuildingCopEquipBoxesUpdater : IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x10

	public BuildingCopEquipBoxesUpdater(LocationBuildingDescription locationBuildingDescription, CopEquipBoxesModel copEquipBoxesModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, PersonalNotificationModel notificationModel, GlobalUISoundModel uiSoundModel, ITargetSubsystem targetSubsystem, BattleScreenContent content, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

