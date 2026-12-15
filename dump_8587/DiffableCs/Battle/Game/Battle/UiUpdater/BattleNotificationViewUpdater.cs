namespace Game.Battle.UiUpdater;

public class BattleNotificationViewUpdater : IUpdater
{
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x10
	private readonly GlobalNotificationView _notificationView; //Field offset: 0x18
	private readonly LocationEventNotificationView _locationEventNotificationView; //Field offset: 0x20
	private readonly GlobalNotificationDescription _globalNotificationDescription; //Field offset: 0x28
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly IntroCinematicModel _introCinematicModel; //Field offset: 0x38

	public BattleNotificationViewUpdater(GlobalNotificationModel globalNotificationModel, IntroCinematicModel introCinematicModel, BattleUISoundModel uiSoundModel, GlobalNotificationView notificationView, LocationEventNotificationView locationEventNotificationView, GlobalNotificationDescription globalNotificationDescription) { }

	public override void Update() { }

}

