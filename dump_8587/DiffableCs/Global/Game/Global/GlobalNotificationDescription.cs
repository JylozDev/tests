namespace Game.Global;

public class GlobalNotificationDescription : ScriptableObject, ISerializationCallbackReceiver
{
	internal enum NotificationType : int
	{
		Default = 0,
		Bet = 1,
		CloseRoom = 2,
		ClanBattle = 3,
		SkinCenterUnlock = 4,
		Debt = 5,
		NewRealm = 6,
		VendorTree = 7,
	}

	[SerializeField]
	private List<GlobalNotificationViewDescription> _notifications; //Field offset: 0x18
	private readonly Dictionary<NotificationType, GlobalNotificationViewDescription> _notificationsDictionary; //Field offset: 0x20

	public IReadOnlyDictionary<NotificationType, GlobalNotificationViewDescription> Notifications
	{
		 get { } //Length: 5
	}

	public GlobalNotificationDescription() { }

	public IReadOnlyDictionary<NotificationType, GlobalNotificationViewDescription> get_Notifications() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

