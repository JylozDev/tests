namespace Game.Realm.Notifications.Views;

public class RealmSectorConquestNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private Animation _animation; //Field offset: 0x20
	[Header("Clan Info")]
	[SerializeField]
	private TextMeshProUGUI _clanName; //Field offset: 0x28
	[SerializeField]
	private ClanEmblemView _clanEmblem; //Field offset: 0x30
	[Header("Notification")]
	[SerializeField]
	private TextLabel<String> _notificationText; //Field offset: 0x38
	[SerializeField]
	private GameObject _notificationDescription; //Field offset: 0x40

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public RealmSectorConquestNotificationView() { }

	public override bool get_IsActive() { }

	public override void Reset() { }

	public void Show(string clanName, Sprite clanEmblem, string sectorName) { }

	private void Update() { }

}

