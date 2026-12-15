namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterTrunkUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public HelicopterTrunkUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, HelicopterModel helicopterModel, VehicleEntityView editor, BattleScreenContent content, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, PartyModel partyModel, IRegisterDisposable registerDisposable, TargetPriorityViewDescription targetPriorityViewDescription, LocalizationKeys localizationKeys) { }

	public override void Update() { }

}

