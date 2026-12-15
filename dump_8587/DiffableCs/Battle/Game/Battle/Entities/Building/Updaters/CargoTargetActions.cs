namespace Game.Battle.Entities.Building.Updaters;

public class CargoTargetActions
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly int _entityId; //Field offset: 0x30
	private readonly ClientCodexModel _codexModel; //Field offset: 0x38
	public readonly TargetAction Take; //Field offset: 0x40
	public readonly TargetAction Arrest; //Field offset: 0x48
	public readonly UnavailableTargetAction UnavailableRole; //Field offset: 0x50
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x58
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x60

	public CargoTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, int entityId, CargoDescription cargoDescription, BattleScreenContent battleScreenContent, ClientCodexModel codexModel) { }

	private void ArrestAction() { }

	private void TakeAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableRoleAction() { }

}

