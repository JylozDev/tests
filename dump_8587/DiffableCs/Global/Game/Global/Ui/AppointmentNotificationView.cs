namespace Game.Global.UI;

public class AppointmentNotificationView : MonoBehaviour, INotificationView
{
	internal enum IconState : int
	{
		Attack = 0,
		Defence = 1,
		Bet = 2,
	}

	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private Animation _animation; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _isWinState; //Field offset: 0x30
	[SerializeField]
	private EnumStateElement<IconState> _iconState; //Field offset: 0x38

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public AppointmentNotificationView() { }

	public override bool get_IsActive() { }

	private void OnDisable() { }

	public override void Reset() { }

	public void SetMessage(string text, bool isWin, IconState iconState) { }

	private void Update() { }

}

