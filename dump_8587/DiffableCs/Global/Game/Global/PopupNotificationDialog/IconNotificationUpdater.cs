namespace Game.Global.PopupNotificationDialog;

public class IconNotificationUpdater : IUpdater
{
	private readonly IconNotificationModel _model; //Field offset: 0x10
	private readonly IconNotificationView _view; //Field offset: 0x18
	private bool _isActive; //Field offset: 0x20

	public IconNotificationUpdater(IconNotificationModel model, IconNotificationView view) { }

	private void HideNotifications() { }

	private void ShowNotification() { }

	private void ShowNotificationsCount() { }

	public override void Update() { }

}

