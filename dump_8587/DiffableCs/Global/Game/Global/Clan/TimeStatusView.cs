namespace Game.Global.Clan;

public class TimeStatusView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<Int32, Int32> _time; //Field offset: 0x20

	public TimeStatusView() { }

	public void Set(int time, TimeStatus timeStatus) { }

	public void Set(TimeSpan timeSpan) { }

}

