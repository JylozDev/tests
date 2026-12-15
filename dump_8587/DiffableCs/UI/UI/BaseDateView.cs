namespace UI;

public abstract class BaseDateView : MonoBehaviour
{
	[SerializeField]
	protected TextMeshProUGUI _date; //Field offset: 0x20

	protected BaseDateView() { }

	public abstract void Set(DateTime date) { }

	public abstract void Set(long milliseconds) { }

	public void Set(long milliseconds, TimeFormat format) { }

	public void Set(TimeSpan timeSpan, TimeFormat format) { }

	private void SetTimerText(ReadOnlySpan<Char> timerText) { }

}

