namespace Game.Battle.Markers.Markers3D.View;

public class CargoWorkbenchMarker3DView : Marker3DView
{
	internal enum CargoWorkbenchMarkerState : int
	{
		Done = 0,
		InProgress = 1,
	}

	[SerializeField]
	private Image _icon; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MarkerTimerView <TimerView>k__BackingField; //Field offset: 0x38
	[EnumInfo(typeof(CargoWorkbenchMarkerState))]
	[SerializeField]
	[Space]
	private EnumStateElement<CargoWorkbenchMarkerState> _stateGroup; //Field offset: 0x40

	public private MarkerTimerView TimerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoWorkbenchMarker3DView() { }

	[CompilerGenerated]
	public MarkerTimerView get_TimerView() { }

	protected virtual void ResetContent() { }

	[CompilerGenerated]
	private void set_TimerView(MarkerTimerView value) { }

	public void SetIcon(Sprite icon) { }

	public void SetState(CargoWorkbenchMarkerState state) { }

}

