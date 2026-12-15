namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationsMoveUpdater : IUpdater
{
	private readonly ResourceNotificationsViewModel _viewsModel; //Field offset: 0x10
	private readonly ResourceNotificationViewDescription _viewDescription; //Field offset: 0x18

	public ResourceNotificationsMoveUpdater(ResourceNotificationsViewModel viewsModel, ResourceNotificationViewDescription viewDescription) { }

	private ResourceNotificationView GetStackView(int index) { }

	public override void Update() { }

}

