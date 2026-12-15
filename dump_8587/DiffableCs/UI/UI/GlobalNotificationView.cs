namespace UI;

public class GlobalNotificationView : MonoBehaviour, INotificationView
{
	internal enum ColorType : int
	{
		Green = 0,
		Red = 1,
		Blue = 2,
		Pink = 3,
		Gold = 4,
	}

	internal enum TextAlign : int
	{
		Left = 0,
		Right = 1,
	}

	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _colorLeftText; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _colorRightText; //Field offset: 0x30
	[SerializeField]
	private Animation _animation; //Field offset: 0x38
	[SerializeField]
	private EnumStateElement<ColorType> _typeStateGroup; //Field offset: 0x40
	[SerializeField]
	private GameObject _timerContainer; //Field offset: 0x48
	[SerializeField]
	private TextLabel<Int32> _time; //Field offset: 0x50
	[SerializeField]
	private Image _icon; //Field offset: 0x58

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public GlobalNotificationView() { }

	public override bool get_IsActive() { }

	private void OnDisable() { }

	public override void Reset() { }

	public void SetIconSprite(Sprite sprite) { }

	public void SetMessage(string text, string colorText, ColorType state, TextAlign align) { }

	public void SetMessageWithTime(string text, string colorText, ColorType state, TextAlign align, long time) { }

	private void Update() { }

}

