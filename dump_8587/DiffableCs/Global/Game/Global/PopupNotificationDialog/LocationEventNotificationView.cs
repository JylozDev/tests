namespace Game.Global.PopupNotificationDialog;

public class LocationEventNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private LocalizedString _startEventTitle; //Field offset: 0x20
	[SerializeField]
	private LocalizedString _finishEventTitle; //Field offset: 0x28
	[SerializeField]
	private Animation _animation; //Field offset: 0x30
	[SerializeField]
	private TMP_Text _text; //Field offset: 0x38
	[SerializeField]
	private Image _icon; //Field offset: 0x40

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public LocationEventNotificationView() { }

	public override bool get_IsActive() { }

	private void OnDisable() { }

	public void Play(bool isStarted, string eventName, Sprite icon) { }

	public override void Reset() { }

	private void Update() { }

}

