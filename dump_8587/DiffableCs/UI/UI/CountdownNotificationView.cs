namespace UI;

public class CountdownNotificationView : MonoBehaviour
{
	[SerializeField]
	private TweenGroup _tween; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x28
	private int _sec; //Field offset: 0x30

	public CountdownNotificationView() { }

	public void SetSecondsRemain(int sec) { }

}

