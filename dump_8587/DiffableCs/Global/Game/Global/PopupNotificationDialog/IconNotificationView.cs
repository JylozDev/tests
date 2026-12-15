namespace Game.Global.PopupNotificationDialog;

public class IconNotificationView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<Int32> _notificationsCountText; //Field offset: 0x20
	[SerializeField]
	private GameObject _notificationsCountObject; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _notificationMessageText; //Field offset: 0x30
	[SerializeField]
	private TweenAnimation _animation; //Field offset: 0x38

	public bool IsPlaying
	{
		 get { } //Length: 27
	}

	public IconNotificationView() { }

	public bool get_IsPlaying() { }

	public void SetActive(bool isActive) { }

	public void SetCount(int count) { }

	public void ShowNotification(LocalizedString localizedMessage) { }

}

