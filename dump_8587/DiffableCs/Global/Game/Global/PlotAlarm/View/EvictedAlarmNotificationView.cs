namespace Game.Global.PlotAlarm.View;

public class EvictedAlarmNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private Animation _animation; //Field offset: 0x20

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public EvictedAlarmNotificationView() { }

	public override bool get_IsActive() { }

	private void OnDisable() { }

	public void Play() { }

	public override void Reset() { }

	private void Update() { }

}

