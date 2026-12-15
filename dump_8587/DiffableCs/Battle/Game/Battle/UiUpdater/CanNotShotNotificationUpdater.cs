namespace Game.Battle.UiUpdater;

public class CanNotShotNotificationUpdater : IUpdater
{
	private readonly ShotInputLockModel _shotInputLockModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x28
	private bool _isShotInputTriggered; //Field offset: 0x30
	private bool _tryAction; //Field offset: 0x31

	public CanNotShotNotificationUpdater(ShotInputLockModel shotInputLockModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, NotificationKeys notificationKeys) { }

	public override void Update() { }

}

