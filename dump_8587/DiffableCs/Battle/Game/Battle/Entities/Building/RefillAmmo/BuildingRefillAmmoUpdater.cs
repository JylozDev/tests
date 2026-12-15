namespace Game.Battle.Entities.Building.RefillAmmo;

public class BuildingRefillAmmoUpdater : IStoppedUpdater
{
	private readonly IStoppedUpdater _updater; //Field offset: 0x10

	public BuildingRefillAmmoUpdater(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, CopEquipBoxModel copEquipBoxModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

