namespace Game.Battle.Markers.Markers3D.View.Components;

public class TimerMarker3DViewComponent : MarkerTimerView
{
	[SerializeField]
	private TMP_Text _timerText; //Field offset: 0x20
	[SerializeField]
	private TextLabel<TimeSpan> _timer; //Field offset: 0x28

	public TimerMarker3DViewComponent() { }

	public virtual void SetColor(Color value) { }

	public virtual void SetTime(long timeMs) { }

	private void SetTime(TimeSpan value) { }

}

