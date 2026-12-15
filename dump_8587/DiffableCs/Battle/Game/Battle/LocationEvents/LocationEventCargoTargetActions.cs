namespace Game.Battle.LocationEvents;

public class LocationEventCargoTargetActions
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly int _entityId; //Field offset: 0x30
	public readonly TargetAction Take; //Field offset: 0x38

	public LocationEventCargoTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, int entityId, CargoDescription cargoDescription, BattleScreenContent battleScreenContent) { }

	private void TakeAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

