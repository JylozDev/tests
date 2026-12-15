namespace Game.Battle.Entities.SafeDoor;

public class SafeDoorNotificationUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly SafeDoorViewDescription _safeDoorViewDescription; //Field offset: 0x20
	private readonly LocationSafeDoorModel _locationSafeDoorModel; //Field offset: 0x28
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x30
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x38
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private bool _isUnlockInProcess; //Field offset: 0x48
	private bool _isUnlocked; //Field offset: 0x49

	public SafeDoorNotificationUpdater(GlobalModel globalModel, BattleModel battleModel, SafeDoorViewDescription safeDoorViewDescription, NotificationKeys notificationKeys, ChatLocalization chatLocalization) { }

	private void UnlockedUpdate() { }

	private void UnlockInProcessUpdate() { }

	public override void Update() { }

}

