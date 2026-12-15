namespace Models.Models.RegionUserReliableNotifications;

public class RegionUserReliableNotificationsModel
{
	private readonly ISetData<ReliableNotificationDescription> _data; //Field offset: 0x10

	public RegionUserReliableNotificationsModel(ISetData<ReliableNotificationDescription> data) { }

	public void Clear() { }

	public void ClearRealmScoped() { }

	public bool IsSet(ReliableNotificationDescription description) { }

	public void Set(ReliableNotificationDescription description) { }

	public void Unset(ReliableNotificationDescription description) { }

}

