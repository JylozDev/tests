namespace Game.Global.Notification;

public class PercentBuffNotificationView : PersonalNotificationView
{
	[SerializeField]
	private Image _image; //Field offset: 0x40
	[SerializeField]
	private TextLabel<Single> _buffLabel; //Field offset: 0x48

	public PercentBuffNotificationView() { }

	public void SetMessage(string text, float buffAmount, Sprite sprite) { }

}

