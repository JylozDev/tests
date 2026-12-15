namespace Game.Battle.Markers.Markers3D.View;

public class BreachMarker3DView : Marker3DView
{
	internal enum BreachMarkerState : int
	{
		Idle = 0,
		InProgress = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private MarkerTimerView <TimerView>k__BackingField; //Field offset: 0x30
	[EnumInfo(typeof(BreachMarkerState))]
	[SerializeField]
	[Space]
	private EnumStateElement<BreachMarkerState> _stateGroup; //Field offset: 0x38

	public private MarkerTimerView TimerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreachMarker3DView() { }

	[CompilerGenerated]
	public MarkerTimerView get_TimerView() { }

	protected virtual void ResetContent() { }

	[CompilerGenerated]
	private void set_TimerView(MarkerTimerView value) { }

	public void SetState(BreachMarkerState state) { }

}

