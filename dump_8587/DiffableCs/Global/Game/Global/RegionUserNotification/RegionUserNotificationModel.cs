namespace Game.Global.RegionUserNotification;

public class RegionUserNotificationModel
{
	private readonly Queue<ClientNotification> _notifications; //Field offset: 0x10

	public bool HasNotification
	{
		 get { } //Length: 64
	}

	public RegionUserNotificationModel() { }

	public void AddNotifications(IEnumerable<ClientNotification> notifications) { }

	public bool get_HasNotification() { }

	public ClientNotification GetNotification() { }

}

