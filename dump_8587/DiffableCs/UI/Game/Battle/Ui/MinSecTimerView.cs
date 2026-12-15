namespace Game.Battle.Ui;

public class MinSecTimerView : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _timerLocalizeStringEvent; //Field offset: 0x20
	private Variable<Int32> _minutes; //Field offset: 0x28
	private Variable<Int32> _seconds; //Field offset: 0x30
	private Variable<Int32> _totalSeconds; //Field offset: 0x38

	public MinSecTimerView() { }

	public void Clear() { }

	public void SetTime(TimeSpan time, bool ceilTotalSeconds = false) { }

}

